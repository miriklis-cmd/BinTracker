using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Mail;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using BinTracker.Core;

namespace BinTracker.Data;

public sealed class FileCommunicationTestChannelGate : ICommunicationTestChannelGate
{
    private readonly string lockDirectory;
    private readonly string environmentKey;

    public FileCommunicationTestChannelGate(string lockDirectory, string environmentKey)
    {
        this.lockDirectory = Path.GetFullPath(lockDirectory);
        this.environmentKey = Convert.ToHexString(SHA256.HashData(
            Encoding.UTF8.GetBytes(environmentKey))).ToLowerInvariant();
    }

    public async ValueTask<IAsyncDisposable> AcquireAsync(
        CommunicationChannel channel, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(lockDirectory);
        var path = Path.Combine(lockDirectory, $"communications-test-{environmentKey}-{channel}.lock");
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                return new Lease(new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite,
                    FileShare.None, 1, FileOptions.Asynchronous));
            }
            catch (IOException)
            {
                await Task.Delay(50, cancellationToken);
            }
        }
    }

    private sealed class Lease(FileStream stream) : IAsyncDisposable
    {
        public ValueTask DisposeAsync() => stream.DisposeAsync();
    }
}

public sealed record GoogleWorkspaceConnectionInput(
    string ClientId,
    string ClientSecret,
    string SenderEmail,
    string SenderDisplayName);

public sealed record TextoConnectionInput(string ApiKey, string Sender);

/// <summary>
/// Provider-specific configuration and submission boundary. Credential material
/// crosses this infrastructure boundary only as write-only connection input and
/// is never returned to application or presentation code.
/// </summary>
public interface ICommunicationProviderGateway
{
    Task<CommunicationTestConnectionStatus> GetStatusAsync(
        CommunicationChannel channel,
        CommunicationEmailProviderKind emailProvider,
        CommunicationSmsProviderKind smsProvider,
        CancellationToken cancellationToken = default);

    Task<CommunicationTestConnectionStatus> ConfigureGoogleWorkspaceAsync(
        GoogleWorkspaceConnectionInput input,
        Func<CancellationToken, Task> authorizePublication,
        CancellationToken cancellationToken = default);

    Task<CommunicationTestConnectionStatus> ConfigureTextoAsync(
        TextoConnectionInput input,
        Func<CancellationToken, Task> authorizePublication,
        CancellationToken cancellationToken = default);

    Task DisconnectAsync(
        CommunicationChannel channel,
        Func<CancellationToken, Task> authorizePublication,
        CancellationToken cancellationToken = default);

    Task<CommunicationTransportResult> SubmitAsync(
        CommunicationTestConnectionStatus connection,
        CommunicationTestSubmission submission,
        CancellationToken cancellationToken = default);
}

internal interface ICommunicationCredentialVault
{
    Task<string?> ReadAsync(string target, CancellationToken cancellationToken = default);
    Task WriteAsync(string target, string payload, CancellationToken cancellationToken = default);
    Task DeleteAsync(string target, CancellationToken cancellationToken = default);
}

internal interface ICommunicationCredentialScope
{
    string ScopeId { get; }
}

internal sealed class WindowsCommunicationCredentialScope : ICommunicationCredentialScope
{
    private const string InstallationFileName = "installation.id";

    internal WindowsCommunicationCredentialScope(string databasePath)
        : this(databasePath, ReadOrCreateInstallationId(DatabaseConfiguration.AppFolder))
    {
    }

    internal WindowsCommunicationCredentialScope(string databasePath, Guid installationId)
    {
        if (installationId == Guid.Empty) throw new ArgumentException("Installation identity is required.");
        var canonicalPath = Path.GetFullPath(databasePath);
        if (!File.Exists(canonicalPath))
            throw new InvalidOperationException("The active database must exist before communications providers are connected.");
        var environmentIdentity = WindowsFileIdentity.Get(canonicalPath);
        ScopeId = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
            $"{installationId:N}|sqlite|{environmentIdentity}"))).ToLowerInvariant();
    }

    public string ScopeId { get; }

    private static Guid ReadOrCreateInstallationId(string appFolder)
    {
        Directory.CreateDirectory(appFolder);
        var path = Path.Combine(appFolder, InstallationFileName);
        if (File.Exists(path))
            return Guid.TryParse(File.ReadAllText(path, Encoding.UTF8).Trim(), out var existing) && existing != Guid.Empty
                ? existing
                : throw new InvalidOperationException("The BinTracker installation identity is invalid.");

        var created = Guid.NewGuid();
        var temporary = path + $".{Guid.NewGuid():N}.tmp";
        File.WriteAllText(temporary, created.ToString("D"), new UTF8Encoding(false, true));
        try
        {
            File.Move(temporary, path, overwrite: false);
            return created;
        }
        catch (IOException) when (File.Exists(path))
        {
            File.Delete(temporary);
            return Guid.TryParse(File.ReadAllText(path, Encoding.UTF8).Trim(), out var winner) && winner != Guid.Empty
                ? winner
                : throw new InvalidOperationException("The BinTracker installation identity is invalid.");
        }
    }
}

internal sealed class WindowsCredentialVault : ICommunicationCredentialVault
{
    private const uint GenericCredential = 1;
    private const uint PersistLocalMachine = 2;
    private const int NotFound = 1168;
    private static readonly SemaphoreSlim Gate = new(1, 1);

    public async Task<string?> ReadAsync(string target, CancellationToken cancellationToken = default)
    {
        RequireWindows();
        await Gate.WaitAsync(cancellationToken);
        try
        {
            if (!CredRead(target, GenericCredential, 0, out var pointer))
            {
                var error = Marshal.GetLastWin32Error();
                if (error == NotFound) return null;
                throw new InvalidOperationException($"Windows Credential Manager read failed ({error}).");
            }
            try
            {
                var credential = Marshal.PtrToStructure<NativeCredential>(pointer);
                if (credential.CredentialBlobSize == 0) return string.Empty;
                var bytes = new byte[credential.CredentialBlobSize];
                Marshal.Copy(credential.CredentialBlob, bytes, 0, bytes.Length);
                return new UTF8Encoding(false, true).GetString(bytes);
            }
            finally
            {
                CredFree(pointer);
            }
        }
        finally
        {
            Gate.Release();
        }
    }

    public async Task WriteAsync(string target, string payload, CancellationToken cancellationToken = default)
    {
        RequireWindows();
        var bytes = new UTF8Encoding(false, true).GetBytes(payload);
        if (bytes.Length is 0 or > 2560)
            throw new InvalidOperationException("The protected provider credential payload is invalid.");
        await Gate.WaitAsync(cancellationToken);
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            var handle = GCHandle.Alloc(bytes, GCHandleType.Pinned);
            try
            {
                var credential = new NativeCredential
                {
                    Type = GenericCredential,
                    TargetName = target,
                    CredentialBlobSize = (uint)bytes.Length,
                    CredentialBlob = handle.AddrOfPinnedObject(),
                    Persist = PersistLocalMachine,
                    UserName = "BinTracker"
                };
                if (!CredWrite(ref credential, 0))
                    throw new InvalidOperationException(
                        $"Windows Credential Manager write failed ({Marshal.GetLastWin32Error()}).");
            }
            finally
            {
                CryptographicOperations.ZeroMemory(bytes);
                handle.Free();
            }
        }
        finally
        {
            Gate.Release();
        }
    }

    public async Task DeleteAsync(string target, CancellationToken cancellationToken = default)
    {
        RequireWindows();
        await Gate.WaitAsync(cancellationToken);
        try
        {
            if (!CredDelete(target, GenericCredential, 0) && Marshal.GetLastWin32Error() != NotFound)
                throw new InvalidOperationException(
                    $"Windows Credential Manager delete failed ({Marshal.GetLastWin32Error()}).");
        }
        finally
        {
            Gate.Release();
        }
    }

    private static void RequireWindows()
    {
        if (!OperatingSystem.IsWindows())
            throw new PlatformNotSupportedException("Communications credentials require Windows Credential Manager.");
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct NativeCredential
    {
        public uint Flags;
        public uint Type;
        [MarshalAs(UnmanagedType.LPWStr)] public string? TargetName;
        [MarshalAs(UnmanagedType.LPWStr)] public string? Comment;
        public System.Runtime.InteropServices.ComTypes.FILETIME LastWritten;
        public uint CredentialBlobSize;
        public IntPtr CredentialBlob;
        public uint Persist;
        public uint AttributeCount;
        public IntPtr Attributes;
        [MarshalAs(UnmanagedType.LPWStr)] public string? TargetAlias;
        [MarshalAs(UnmanagedType.LPWStr)] public string? UserName;
    }

    [DllImport("advapi32.dll", EntryPoint = "CredReadW", CharSet = CharSet.Unicode,
        SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CredRead(string target, uint type, uint flags, out IntPtr credential);

    [DllImport("advapi32.dll", EntryPoint = "CredWriteW", CharSet = CharSet.Unicode,
        SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CredWrite(ref NativeCredential credential, uint flags);

    [DllImport("advapi32.dll", EntryPoint = "CredDeleteW", CharSet = CharSet.Unicode,
        SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CredDelete(string target, uint type, uint flags);

    [DllImport("advapi32.dll")]
    private static extern void CredFree(IntPtr credential);
}

internal sealed record GoogleWorkspaceCredential(
    int FormatVersion,
    long Revision,
    string ClientId,
    string ClientSecret,
    string RefreshToken,
    Guid ConnectionId,
    string SenderEmail,
    string SenderDisplayName,
    DateTime VerifiedUtc);

internal sealed record TextoCredential(
    int FormatVersion,
    long Revision,
    string ApiKey,
    Guid ConnectionId,
    string Sender,
    DateTime VerifiedUtc);

internal interface IGoogleWorkspaceAuthorizer
{
    Task<GoogleWorkspaceCredential> AuthorizeAsync(
        GoogleWorkspaceConnectionInput input,
        long revision,
        CancellationToken cancellationToken = default);
}

internal sealed record GoogleAuthorizationGrant(
    string Code,
    string CodeVerifier,
    string RedirectUri);

internal interface IGoogleDesktopAuthorizationFlow
{
    Task<GoogleAuthorizationGrant> ReceiveAsync(
        string clientId,
        string sender,
        string scope,
        CancellationToken cancellationToken = default);
}

internal sealed class GoogleLoopbackAuthorizationFlow(Action<string> openBrowser, TimeSpan callbackTimeout)
    : IGoogleDesktopAuthorizationFlow
{
    internal GoogleLoopbackAuthorizationFlow() : this(OpenBrowser, TimeSpan.FromMinutes(5)) { }

    private static void OpenBrowser(string uri)
    {
        using var browser = Process.Start(new ProcessStartInfo(uri) { UseShellExecute = true });
    }

    public async Task<GoogleAuthorizationGrant> ReceiveAsync(
        string clientId, string sender, string scope, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var verifier = Base64Url(RandomNumberGenerator.GetBytes(64));
        var challenge = Base64Url(SHA256.HashData(Encoding.ASCII.GetBytes(verifier)));
        var state = Base64Url(RandomNumberGenerator.GetBytes(32));
        using var listener = StartLoopbackListener(out var redirectUri);
        var authorizeUri = "https://accounts.google.com/o/oauth2/v2/auth?" + Query(new Dictionary<string, string>
        {
            ["client_id"] = clientId,
            ["redirect_uri"] = redirectUri,
            ["response_type"] = "code",
            ["scope"] = scope,
            ["access_type"] = "offline",
            ["prompt"] = "consent",
            ["code_challenge"] = challenge,
            ["code_challenge_method"] = "S256",
            ["state"] = state,
            ["login_hint"] = sender
        });
        openBrowser(authorizeUri);

        var callback = listener.GetContextAsync();
        HttpListenerContext context;
        try
        {
            context = await callback.WaitAsync(callbackTimeout, cancellationToken);
        }
        catch (Exception ex) when (ex is TimeoutException or OperationCanceledException)
        {
            // WaitAsync only cancels the wait. Close the listener and observe its pending receive before allowing a retry.
            listener.Close();
            try { await callback; }
            catch (Exception closed) when (closed is HttpListenerException or ObjectDisposedException) { }
            if (ex is OperationCanceledException) throw;
            throw new TimeoutException("Google did not return control to BinTracker. If the browser showed an error, " +
                "close that tab and check the Desktop OAuth client settings with your Google Workspace administrator before trying again.", ex);
        }
        var query = ParseQuery(context.Request.Url?.Query);
        await RespondAsync(context.Response, query.ContainsKey("code")
            ? "Google Workspace authorization received. Return to BinTracker."
            : "Google Workspace authorization was not completed.", cancellationToken);
        if (!query.TryGetValue("state", out var returnedState) ||
            !CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(state), Encoding.UTF8.GetBytes(returnedState)))
            throw new InvalidOperationException("Google OAuth state validation failed.");
        if (query.TryGetValue("error", out var oauthError))
            throw new InvalidOperationException($"Google authorization failed: {Safe(oauthError)}.");
        if (!query.TryGetValue("code", out var code) || string.IsNullOrWhiteSpace(code))
            throw new InvalidOperationException("Google authorization did not return a code.");
        return new(code, verifier, redirectUri);
    }

    private static HttpListener StartLoopbackListener(out string redirectUri)
    {
        for (var attempt = 0; attempt < 5; attempt++)
        {
            var probe = new TcpListener(IPAddress.Loopback, 0);
            probe.Start();
            var port = ((IPEndPoint)probe.LocalEndpoint).Port;
            probe.Stop();
            var listener = new HttpListener();
            redirectUri = $"http://127.0.0.1:{port}/";
            listener.Prefixes.Add(redirectUri);
            try { listener.Start(); return listener; }
            catch (HttpListenerException) { listener.Close(); }
        }
        throw new InvalidOperationException("A local Google OAuth callback listener could not be started.");
    }

    private static async Task RespondAsync(HttpListenerResponse response, string text, CancellationToken token)
    {
        var bytes = Encoding.UTF8.GetBytes($"<!doctype html><meta charset=\"utf-8\"><title>BinTracker</title><p>{WebUtility.HtmlEncode(text)}</p>");
        response.StatusCode = 200;
        response.ContentType = "text/html; charset=utf-8";
        response.ContentLength64 = bytes.Length;
        await response.OutputStream.WriteAsync(bytes, token);
        response.Close();
    }

    private static Dictionary<string, string> ParseQuery(string? query)
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var part in (query ?? string.Empty).TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var pair = part.Split('=', 2);
            values[Uri.UnescapeDataString(pair[0].Replace('+', ' '))] =
                pair.Length == 1 ? string.Empty : Uri.UnescapeDataString(pair[1].Replace('+', ' '));
        }
        return values;
    }

    private static string Query(IReadOnlyDictionary<string, string> values) => string.Join("&",
        values.Select(x => $"{Uri.EscapeDataString(x.Key)}={Uri.EscapeDataString(x.Value)}"));
    private static string Base64Url(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    private static string Safe(string? value) => string.IsNullOrWhiteSpace(value)
        ? "unknown"
        : new string(value.Where(c => !char.IsControl(c)).Take(200).ToArray());
}

internal sealed class GoogleWorkspaceDesktopAuthorizer : IGoogleWorkspaceAuthorizer
{
    private const string AuthorizationScope = "openid email https://www.googleapis.com/auth/gmail.send";
    private readonly HttpClient http;
    private readonly IGoogleDesktopAuthorizationFlow flow;

    internal GoogleWorkspaceDesktopAuthorizer(HttpClient http)
        : this(http, new GoogleLoopbackAuthorizationFlow()) { }

    internal GoogleWorkspaceDesktopAuthorizer(HttpClient http, IGoogleDesktopAuthorizationFlow flow)
    {
        this.http = http;
        this.flow = flow;
    }

    public async Task<GoogleWorkspaceCredential> AuthorizeAsync(
        GoogleWorkspaceConnectionInput input,
        long revision,
        CancellationToken cancellationToken = default)
    {
        var clientId = Required(input.ClientId, 512, "Google OAuth client ID");
        var clientSecret = Required(input.ClientSecret, 512, "Google OAuth client secret");
        var sender = RequireEmail(input.SenderEmail, "Google Workspace sender");
        var displayName = Optional(input.SenderDisplayName, 150, "Sender display name");
        var grant = await flow.ReceiveAsync(clientId, sender, AuthorizationScope, cancellationToken);

        using var tokenResponse = await http.PostAsync("https://oauth2.googleapis.com/token",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["client_id"] = clientId,
                ["client_secret"] = clientSecret,
                ["code"] = grant.Code,
                ["code_verifier"] = grant.CodeVerifier,
                ["redirect_uri"] = grant.RedirectUri,
                ["grant_type"] = "authorization_code"
            }), cancellationToken);
        var token = await ReadTokenAsync(tokenResponse, requireRefreshToken: true, cancellationToken);
        using var identityRequest = new HttpRequestMessage(HttpMethod.Get,
            "https://openidconnect.googleapis.com/v1/userinfo");
        identityRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
        using var identityResponse = await http.SendAsync(identityRequest, cancellationToken);
        if (!identityResponse.IsSuccessStatusCode)
            throw new InvalidOperationException($"Google OpenID identity verification failed ({(int)identityResponse.StatusCode}).");
        var identity = await identityResponse.Content.ReadFromJsonAsync<GoogleUserInfo>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("Google OpenID identity verification returned no identity.");
        if (!identity.EmailVerified || string.IsNullOrWhiteSpace(identity.Email))
            throw new InvalidOperationException("Google did not return a verified account email.");
        if (!string.Equals(identity.Email, sender, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException(
                $"Google authorized '{Safe(identity.Email)}', not the configured sender '{sender}'.");
        return new(2, revision, clientId, clientSecret, token.RefreshToken!, Guid.NewGuid(), sender, displayName, DateTime.UtcNow);
    }

    internal static async Task<GoogleToken> ReadTokenAsync(
        HttpResponseMessage response, bool requireRefreshToken, CancellationToken cancellationToken)
    {
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"Google token exchange failed ({(int)response.StatusCode}).");
        var token = await response.Content.ReadFromJsonAsync<GoogleToken>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("Google token exchange returned no token.");
        if (string.IsNullOrWhiteSpace(token.AccessToken) ||
            requireRefreshToken && string.IsNullOrWhiteSpace(token.RefreshToken))
            throw new InvalidOperationException("Google token exchange returned incomplete authorization evidence.");
        return token;
    }

    private static string Required(string value, int maximum, string name) =>
        string.IsNullOrWhiteSpace(value) || value.Trim().Length > maximum
            ? throw new ArgumentException($"{name} is required and must be at most {maximum} characters.")
            : value.Trim();
    private static string Optional(string value, int maximum, string name) =>
        value.Trim().Length > maximum ? throw new ArgumentException($"{name} is too long.") : value.Trim();
    private static string RequireEmail(string value, string name)
    {
        var trimmed = Required(value, 300, name);
        var address = new MailAddress(trimmed);
        if (!string.Equals(address.Address, trimmed, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException($"{name} must be one email address.");
        return address.Address;
    }
    private static string Safe(string? value) => string.IsNullOrWhiteSpace(value)
        ? "unknown"
        : new string(value.Where(c => !char.IsControl(c)).Take(200).ToArray());
}

public sealed class WindowsCommunicationProviderGateway : ICommunicationProviderGateway
{
    private static readonly HttpClient SharedHttp = new() { Timeout = TimeSpan.FromSeconds(30) };
    private readonly HttpClient http;
    private readonly ICommunicationCredentialVault vault;
    private readonly IGoogleWorkspaceAuthorizer googleAuthorizer;
    private readonly string googleTarget;
    private readonly string textoTarget;

    public WindowsCommunicationProviderGateway()
        : this(SharedHttp, new WindowsCredentialVault(), new GoogleWorkspaceDesktopAuthorizer(SharedHttp),
            new WindowsCommunicationCredentialScope(DatabaseSetup.ActiveSqlitePath))
    {
    }

    internal WindowsCommunicationProviderGateway(
        HttpClient http,
        ICommunicationCredentialVault vault,
        IGoogleWorkspaceAuthorizer googleAuthorizer,
        ICommunicationCredentialScope scope)
    {
        this.http = http;
        this.vault = vault;
        this.googleAuthorizer = googleAuthorizer;
        googleTarget = $"BinTracker/Communications/{scope.ScopeId}/GoogleWorkspace";
        textoTarget = $"BinTracker/Communications/{scope.ScopeId}/Texto";
    }

    public async Task<CommunicationTestConnectionStatus> GetStatusAsync(
        CommunicationChannel channel,
        CommunicationEmailProviderKind emailProvider,
        CommunicationSmsProviderKind smsProvider,
        CancellationToken cancellationToken = default)
    {
        if (channel == CommunicationChannel.Email)
        {
            if (emailProvider == CommunicationEmailProviderKind.None)
                return Disabled(channel, "None", "Provider is set to None.");
            if (emailProvider is CommunicationEmailProviderKind.MicrosoftGraph or CommunicationEmailProviderKind.SecureSmtp)
                return Disabled(channel, EmailName(emailProvider), $"{EmailName(emailProvider)} is preserved but unavailable in this build.");
            var credential = await ReadAsync<GoogleWorkspaceCredential>(googleTarget, cancellationToken);
            return credential is null || credential.FormatVersion != 2 || credential.ConnectionId == Guid.Empty
                ? Disabled(channel, "Google Workspace", "Authorization required. Enter the Desktop OAuth client and authorize Google Workspace.")
                : Ready(channel, "Google Workspace", FormatSender(credential.SenderDisplayName, credential.SenderEmail),
                    credential.Revision, credential.ConnectionId, credential.VerifiedUtc);
        }

        if (smsProvider == CommunicationSmsProviderKind.None)
            return Disabled(channel, "None", "Provider is set to None.");
        var texto = await ReadAsync<TextoCredential>(textoTarget, cancellationToken);
        return texto is null || texto.FormatVersion != 2 || texto.ConnectionId == Guid.Empty
            ? Disabled(channel, "Texto", "Configuration required. Enter the Texto API key and registered sender.")
            : Ready(channel, "Texto", texto.Sender, texto.Revision, texto.ConnectionId, texto.VerifiedUtc);
    }

    public async Task<CommunicationTestConnectionStatus> ConfigureGoogleWorkspaceAsync(
        GoogleWorkspaceConnectionInput input,
        Func<CancellationToken, Task> authorizePublication,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        var current = await ReadAsync<GoogleWorkspaceCredential>(googleTarget, cancellationToken);
        var credential = await googleAuthorizer.AuthorizeAsync(input, checked((current?.Revision ?? 0) + 1), cancellationToken);
        await authorizePublication(cancellationToken);
        await WriteAsync(googleTarget, credential, cancellationToken);
        return Ready(CommunicationChannel.Email, "Google Workspace",
            FormatSender(credential.SenderDisplayName, credential.SenderEmail), credential.Revision,
            credential.ConnectionId, credential.VerifiedUtc);
    }

    public async Task<CommunicationTestConnectionStatus> ConfigureTextoAsync(
        TextoConnectionInput input,
        Func<CancellationToken, Task> authorizePublication,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        var apiKey = Required(input.ApiKey, 512, "Texto API key");
        var sender = Required(input.Sender, 40, "Texto registered sender or dedicated number");
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://api.texto.com.au/balance");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        using var response = await http.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"Texto verification failed ({(int)response.StatusCode}).");
        await authorizePublication(cancellationToken);
        var current = await ReadAsync<TextoCredential>(textoTarget, cancellationToken);
        var credential = new TextoCredential(2, checked((current?.Revision ?? 0) + 1),
            apiKey, Guid.NewGuid(), sender, DateTime.UtcNow);
        await WriteAsync(textoTarget, credential, cancellationToken);
        return Ready(CommunicationChannel.Sms, "Texto", sender, credential.Revision,
            credential.ConnectionId, credential.VerifiedUtc,
            "Texto API credential verified; sender acceptance requires a confirmed test.");
    }

    public async Task DisconnectAsync(CommunicationChannel channel,
        Func<CancellationToken, Task> authorizePublication,
        CancellationToken cancellationToken = default)
    {
        await authorizePublication(cancellationToken);
        await vault.DeleteAsync(channel == CommunicationChannel.Email ? googleTarget : textoTarget, cancellationToken);
    }

    public async Task<CommunicationTransportResult> SubmitAsync(
        CommunicationTestConnectionStatus connection,
        CommunicationTestSubmission submission,
        CancellationToken cancellationToken = default)
    {
        if (submission.Channel == CommunicationChannel.Email && connection.Provider == "Google Workspace")
            return await SubmitGoogleAsync(connection, submission, cancellationToken);
        if (submission.Channel == CommunicationChannel.Sms && connection.Provider == "Texto")
            return await SubmitTextoAsync(connection, submission, cancellationToken);
        throw new InvalidOperationException("The selected provider is unavailable in this build.");
    }

    private async Task<CommunicationTransportResult> SubmitGoogleAsync(
        CommunicationTestConnectionStatus connection,
        CommunicationTestSubmission submission,
        CancellationToken cancellationToken)
    {
        var credential = await ReadAsync<GoogleWorkspaceCredential>(googleTarget, cancellationToken)
            ?? throw new InvalidOperationException("Google Workspace authorization is missing.");
        if (credential.FormatVersion != 2 || credential.ConnectionId == Guid.Empty)
            throw new InvalidOperationException("Google Workspace authorization must be reconnected.");
        if (credential.Revision != connection.ConfigurationRevision ||
            !string.Equals(FormatSender(credential.SenderDisplayName, credential.SenderEmail), connection.Sender, StringComparison.Ordinal))
            throw new InvalidOperationException("Google Workspace configuration changed. Review and confirm again.");
        string accessToken;
        try
        {
            using var tokenResponse = await http.PostAsync("https://oauth2.googleapis.com/token",
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["client_id"] = credential.ClientId,
                    ["client_secret"] = credential.ClientSecret,
                    ["refresh_token"] = credential.RefreshToken,
                    ["grant_type"] = "refresh_token"
                }), cancellationToken);
            accessToken = (await GoogleWorkspaceDesktopAuthorizer.ReadTokenAsync(
                tokenResponse, requireRefreshToken: false, cancellationToken)).AccessToken;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return new(CommunicationTestOutcome.Failed, Diagnostic: "Google authorization refresh failed; reconnect Google Workspace.");
        }

        var mime = BuildMime(credential, submission);
        var raw = Base64Url(Encoding.UTF8.GetBytes(mime));
        using var request = new HttpRequestMessage(HttpMethod.Post,
            "https://gmail.googleapis.com/gmail/v1/users/me/messages/send");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        request.Content = JsonContent.Create(new { raw });
        try
        {
            using var response = await http.SendAsync(request, cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                var sent = await response.Content.ReadFromJsonAsync<GmailSentMessage>(cancellationToken: cancellationToken);
                return string.IsNullOrWhiteSpace(sent?.Id)
                    ? new(CommunicationTestOutcome.Uncertain, Diagnostic: "Gmail accepted the request but returned no message identity.")
                    : new(CommunicationTestOutcome.Accepted, sent.Id, "Gmail API accepted the message; delivery is not yet observed.");
            }
            var (backoff, apiDisabled) = await ReadGmailRejectionAsync(response, cancellationToken);
            if (apiDisabled)
                return new(CommunicationTestOutcome.Failed, Diagnostic:
                    "Gmail API is disabled. Enable Gmail API in the same Google Cloud project as the OAuth client.");
            return response.StatusCode == HttpStatusCode.RequestTimeout || (int)response.StatusCode >= 500
                ? new(CommunicationTestOutcome.Uncertain, Diagnostic: $"Gmail returned {(int)response.StatusCode}; acceptance is uncertain.", BackoffUntilUtc: backoff)
                : new(CommunicationTestOutcome.Failed, Diagnostic: $"Gmail rejected the request ({(int)response.StatusCode}).", BackoffUntilUtc: backoff);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or OperationCanceledException)
        {
            return new(CommunicationTestOutcome.Uncertain, Diagnostic: "The Gmail response was not observed; acceptance is uncertain.");
        }
    }

    private async Task<CommunicationTransportResult> SubmitTextoAsync(
        CommunicationTestConnectionStatus connection,
        CommunicationTestSubmission submission,
        CancellationToken cancellationToken)
    {
        var credential = await ReadAsync<TextoCredential>(textoTarget, cancellationToken)
            ?? throw new InvalidOperationException("Texto configuration is missing.");
        if (credential.FormatVersion != 2 || credential.ConnectionId == Guid.Empty)
            throw new InvalidOperationException("Texto configuration must be reconnected.");
        if (credential.Revision != connection.ConfigurationRevision ||
            !string.Equals(credential.Sender, connection.Sender, StringComparison.Ordinal))
            throw new InvalidOperationException("Texto configuration changed. Review and confirm again.");
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.texto.com.au/send");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", credential.ApiKey);
        request.Content = JsonContent.Create(new
        {
            to = submission.Destination,
            message = submission.Body,
            sender = credential.Sender
        });
        try
        {
            using var response = await http.SendAsync(request, cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                var sent = await response.Content.ReadFromJsonAsync<TextoSendResponse>(cancellationToken: cancellationToken);
                return string.IsNullOrWhiteSpace(sent?.MessageId)
                    ? new(CommunicationTestOutcome.Uncertain, Diagnostic: "Texto accepted the request but returned no message identity.")
                    : new(CommunicationTestOutcome.Accepted, sent.MessageId, "Texto accepted the SMS; delivery is not yet observed.");
            }
            DateTime? backoff = response.StatusCode == HttpStatusCode.TooManyRequests
                ? RetryAfterOrDefault(response)
                : null;
            return response.StatusCode == HttpStatusCode.RequestTimeout || (int)response.StatusCode >= 500
                ? new(CommunicationTestOutcome.Uncertain, Diagnostic: $"Texto returned {(int)response.StatusCode}; acceptance is uncertain.", BackoffUntilUtc: backoff)
                : new(CommunicationTestOutcome.Failed, Diagnostic: $"Texto rejected the request ({(int)response.StatusCode}).", BackoffUntilUtc: backoff);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or OperationCanceledException)
        {
            return new(CommunicationTestOutcome.Uncertain, Diagnostic: "The Texto response was not observed; acceptance is uncertain.");
        }
    }

    private async Task<T?> ReadAsync<T>(string target, CancellationToken token) where T : class
    {
        var json = await vault.ReadAsync(target, token);
        if (json is null) return null;
        try { return JsonSerializer.Deserialize<T>(json); }
        catch (JsonException) { throw new InvalidOperationException("Windows protected provider configuration is invalid; reconnect the provider."); }
    }

    private Task WriteAsync<T>(string target, T value, CancellationToken token) =>
        vault.WriteAsync(target, JsonSerializer.Serialize(value), token);

    private static CommunicationTestConnectionStatus Disabled(
        CommunicationChannel channel, string provider, string status) =>
        new(channel, provider, string.Empty, 0, string.Empty, false, false, status);

    private static CommunicationTestConnectionStatus Ready(
        CommunicationChannel channel, string provider, string sender, long revision, Guid connectionId, DateTime verifiedUtc,
        string? status = null) =>
        new(channel, provider, sender, revision, connectionId.ToString("N"), true, true,
            status ?? $"Configured and verified {verifiedUtc.ToLocalTime():dd/MM/yyyy HH:mm:ss}.", verifiedUtc);

    private static string EmailName(CommunicationEmailProviderKind provider) => provider switch
    {
        CommunicationEmailProviderKind.GmailApi => "Google Workspace",
        CommunicationEmailProviderKind.MicrosoftGraph => "Microsoft 365",
        CommunicationEmailProviderKind.SecureSmtp => "Secure SMTP",
        _ => "None"
    };

    private static string FormatSender(string displayName, string email) =>
        string.IsNullOrWhiteSpace(displayName) ? email : $"{displayName} <{email}>";

    private static string BuildMime(GoogleWorkspaceCredential credential, CommunicationTestSubmission submission)
    {
        var domain = credential.SenderEmail[(credential.SenderEmail.IndexOf('@') + 1)..];
        var display = string.IsNullOrWhiteSpace(credential.SenderDisplayName)
            ? string.Empty
            : $"=?UTF-8?B?{Convert.ToBase64String(Encoding.UTF8.GetBytes(credential.SenderDisplayName))}?= ";
        var subject = $"=?UTF-8?B?{Convert.ToBase64String(Encoding.UTF8.GetBytes(submission.Subject))}?=";
        var body = Convert.ToBase64String(Encoding.UTF8.GetBytes(submission.Body));
        return string.Join("\r\n",
            $"From: {display}<{credential.SenderEmail}>",
            $"To: {submission.Destination}",
            $"Subject: {subject}",
            $"Date: {DateTimeOffset.UtcNow:R}",
            $"Message-ID: <bintracker-test-{submission.ClientOperationId:N}@{domain}>",
            "MIME-Version: 1.0",
            "Content-Type: text/plain; charset=utf-8",
            "Content-Transfer-Encoding: base64",
            string.Empty,
            body);
    }

    private static async Task<(DateTime? Backoff, bool ApiDisabled)> ReadGmailRejectionAsync(
        HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.StatusCode == HttpStatusCode.TooManyRequests)
            return (RetryAfterOrDefault(response), false);
        if (response.StatusCode != HttpStatusCode.Forbidden) return default;
        try
        {
            using var body = JsonDocument.Parse(await response.Content.ReadAsStreamAsync(cancellationToken));
            var error = body.RootElement.GetProperty("error");
            if (error.TryGetProperty("details", out var details) && details.ValueKind == JsonValueKind.Array &&
                details.EnumerateArray().Any(detail =>
                    HasJsonString(detail, "@type", "type.googleapis.com/google.rpc.ErrorInfo") &&
                    HasJsonString(detail, "domain", "googleapis.com") &&
                    HasJsonString(detail, "reason", "SERVICE_DISABLED") &&
                    detail.TryGetProperty("metadata", out var metadata) &&
                    HasJsonString(metadata, "service", "gmail.googleapis.com")))
                return (null, true);

            var rateLimited = error.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Array &&
                errors.EnumerateArray().Any(item => HasJsonString(item, "reason", "rateLimitExceeded") ||
                    HasJsonString(item, "reason", "userRateLimitExceeded"));
            return (rateLimited ? RetryAfterOrDefault(response) : null, false);
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            return default;
        }
    }

    private static bool HasJsonString(JsonElement element, string property, string value) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(property, out var item) &&
        item.ValueKind == JsonValueKind.String && item.ValueEquals(value);

    private static DateTime RetryAfterOrDefault(HttpResponseMessage response)
    {
        if (response.Headers.RetryAfter?.Date is { } date) return date.UtcDateTime;
        if (response.Headers.RetryAfter?.Delta is { } delta) return DateTime.UtcNow.Add(delta);
        return DateTime.UtcNow.AddMinutes(1);
    }

    private static string Required(string value, int maximum, string name) =>
        string.IsNullOrWhiteSpace(value) || value.Trim().Length > maximum
            ? throw new ArgumentException($"{name} is required and must be at most {maximum} characters.")
            : value.Trim();
    private static string Base64Url(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

}

internal sealed record GoogleToken(
    [property: JsonPropertyName("access_token")] string AccessToken,
    [property: JsonPropertyName("refresh_token")] string? RefreshToken);
internal sealed record GoogleUserInfo(
    [property: JsonPropertyName("email")] string Email,
    [property: JsonPropertyName("email_verified")] bool EmailVerified);
internal sealed record GmailSentMessage([property: JsonPropertyName("id")] string Id);
internal sealed record TextoSendResponse([property: JsonPropertyName("message_id")] string MessageId);
