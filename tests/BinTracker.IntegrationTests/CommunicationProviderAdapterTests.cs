using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Web;
using BinTracker.Core;
using BinTracker.Data;
using Xunit;

namespace BinTracker.IntegrationTests;

public sealed class CommunicationProviderAdapterTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Google_callback_cancel_or_timeout_releases_listener_preserves_connection_and_allows_retry(bool cancel)
    {
        var vault = new MemoryVault();
        var existing = Gateway(new QueueHandler(), vault, new FakeGoogleAuthorizer());
        var input = new GoogleWorkspaceConnectionInput("client", "secret", "sender@example.test", "Accounts");
        var saved = await existing.ConfigureGoogleWorkspaceAsync(input, _ => Task.CompletedTask);
        var provider = new QueueHandler(
            Json(HttpStatusCode.OK, """{"access_token":"access-token","refresh_token":"refresh-token"}"""),
            Json(HttpStatusCode.OK, """{"email":"sender@example.test","email_verified":true}"""));
        using var http = new HttpClient(provider);
        var browserOpened = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        var flow = new GoogleLoopbackAuthorizationFlow(uri =>
            browserOpened.SetResult(HttpUtility.ParseQueryString(new Uri(uri).Query)["redirect_uri"]
                ?? throw new InvalidOperationException("Missing callback URI.")),
            cancel ? TimeSpan.FromSeconds(20) : TimeSpan.FromMilliseconds(200));
        var interrupted = CreateGateway(flow);
        using var cancellation = new CancellationTokenSource();
        var connect = interrupted.ConfigureGoogleWorkspaceAsync(input, _ => Task.CompletedTask, cancellation.Token);
        if (await Task.WhenAny(browserOpened.Task, connect).WaitAsync(TimeSpan.FromSeconds(5)) == connect)
            await connect;
        var redirect = await browserOpened.Task.WaitAsync(TimeSpan.FromSeconds(5));
        if (cancel)
        {
            cancellation.Cancel();
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => connect.WaitAsync(TimeSpan.FromSeconds(5)));
        }
        else
        {
            var timeout = await Assert.ThrowsAsync<TimeoutException>(() => connect);
            Assert.Contains("Google did not return control to BinTracker", timeout.Message, StringComparison.Ordinal);
            Assert.Contains("If the browser showed an error", timeout.Message, StringComparison.Ordinal);
        }
        using (var released = new HttpListener())
        {
            released.Prefixes.Add(redirect);
            released.Start();
        }
        var stillSaved = await interrupted.GetStatusAsync(CommunicationChannel.Email,
            CommunicationEmailProviderKind.GmailApi, CommunicationSmsProviderKind.None);
        Assert.Equal(saved.ConfigurationIdentity, stillSaved.ConfigurationIdentity);
        Assert.Equal(1, vault.WriteCount);
        Assert.Empty(provider.Requests);

        using var browser = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        Task<string>? callback = null;
        var retry = new GoogleLoopbackAuthorizationFlow(uri =>
        {
            var query = HttpUtility.ParseQueryString(new Uri(uri).Query);
            callback = browser.GetStringAsync($"{query["redirect_uri"]}?state={query["state"]}&code=fake-code");
        }, TimeSpan.FromSeconds(5));
        var reconnected = await CreateGateway(retry).ConfigureGoogleWorkspaceAsync(input, _ => Task.CompletedTask);
        Assert.Contains("authorization received", await Assert.IsAssignableFrom<Task<string>>(callback), StringComparison.Ordinal);
        Assert.NotEqual(saved.ConfigurationIdentity, reconnected.ConfigurationIdentity);
        Assert.Equal(2, vault.WriteCount);
        Assert.Equal(2, provider.Requests.Count);
        Assert.DoesNotContain(provider.Requests, request => request.Uri.Contains("/messages/send", StringComparison.Ordinal));

        WindowsCommunicationProviderGateway CreateGateway(IGoogleDesktopAuthorizationFlow authorizationFlow) =>
            new(http, vault, new GoogleWorkspaceDesktopAuthorizer(http, authorizationFlow), new FakeScope("primary-environment"));
    }

    [Fact]
    public async Task Google_desktop_authorization_uses_openid_verified_email_and_send_only_gmail_permission()
    {
        var handler = new QueueHandler(
            Json(HttpStatusCode.OK, "{\"access_token\":\"access-token\",\"refresh_token\":\"refresh-token\"}"),
            Json(HttpStatusCode.OK, "{\"email\":\"sender@example.test\",\"email_verified\":true}"));
        var flow = new FakeGoogleFlow();
        var authorizer = new GoogleWorkspaceDesktopAuthorizer(new HttpClient(handler), flow);

        var credential = await authorizer.AuthorizeAsync(new(
            "desktop-client.apps.googleusercontent.com", "secret", "sender@example.test", "Bin Tracker"), 4);

        Assert.Equal("sender@example.test", credential.SenderEmail);
        Assert.Contains("openid", flow.Scope, StringComparison.Ordinal);
        Assert.Contains("email", flow.Scope, StringComparison.Ordinal);
        Assert.Contains("https://www.googleapis.com/auth/gmail.send", flow.Scope, StringComparison.Ordinal);
        Assert.DoesNotContain("gmail.readonly", flow.Scope, StringComparison.Ordinal);
        Assert.Equal("https://openidconnect.googleapis.com/v1/userinfo", handler.Requests[1].Uri);
        Assert.DoesNotContain(handler.Requests, x => x.Uri.Contains("gmail/v1/users/me/profile", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("{\"email\":\"other@example.test\",\"email_verified\":true}")]
    [InlineData("{\"email\":\"sender@example.test\",\"email_verified\":false}")]
    [InlineData("{\"email\":\"\",\"email_verified\":true}")]
    public async Task Google_invalid_mismatched_or_unverified_identity_writes_no_credential(string identityJson)
    {
        var handler = new QueueHandler(
            Json(HttpStatusCode.OK, "{\"access_token\":\"access-token\",\"refresh_token\":\"refresh-token\"}"),
            Json(HttpStatusCode.OK, identityJson));
        var vault = new MemoryVault();
        var authorizer = new GoogleWorkspaceDesktopAuthorizer(new HttpClient(handler), new FakeGoogleFlow());
        var gateway = new WindowsCommunicationProviderGateway(
            new HttpClient(handler), vault, authorizer, new FakeScope("identity-rejection"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => gateway.ConfigureGoogleWorkspaceAsync(new(
            "desktop-client.apps.googleusercontent.com", "secret", "sender@example.test", "Bin Tracker"),
            _ => Task.CompletedTask));

        Assert.Equal(0, vault.WriteCount);
    }

    [Fact]
    public async Task Credential_scope_retains_restart_but_isolates_replacement_and_test_copy()
    {
        var vault = new MemoryVault();
        var live = new FakeScope("installation-A-physical-live");
        var replacement = new FakeScope("installation-A-physical-restored");
        var authorizer = new FakeGoogleAuthorizer();
        var first = new WindowsCommunicationProviderGateway(new HttpClient(new QueueHandler()), vault, authorizer, live);
        await first.ConfigureGoogleWorkspaceAsync(new("client", "secret", "sender@example.test", string.Empty),
            _ => Task.CompletedTask);

        var restarted = new WindowsCommunicationProviderGateway(new HttpClient(new QueueHandler()), vault, authorizer, live);
        Assert.True((await restarted.GetStatusAsync(CommunicationChannel.Email,
            CommunicationEmailProviderKind.GmailApi, CommunicationSmsProviderKind.None)).IsConfigured);

        var restored = new WindowsCommunicationProviderGateway(new HttpClient(new QueueHandler()), vault, authorizer, replacement);
        Assert.False((await restored.GetStatusAsync(CommunicationChannel.Email,
            CommunicationEmailProviderKind.GmailApi, CommunicationSmsProviderKind.None)).IsConfigured);
        await restored.ConfigureGoogleWorkspaceAsync(new("copy-client", "copy-secret", "copy@example.test", string.Empty),
            _ => Task.CompletedTask);

        var liveStatus = await restarted.GetStatusAsync(CommunicationChannel.Email,
            CommunicationEmailProviderKind.GmailApi, CommunicationSmsProviderKind.None);
        Assert.True(liveStatus.IsConfigured);
        Assert.Contains("sender@example.test", liveStatus.Sender);
        Assert.Equal(2, vault.WriteCount);
        Assert.Equal(2, vault.Targets.Count);
    }

    [Fact]
    public void Windows_scope_uses_installation_and_physical_identity_not_path_or_database_bytes_alone()
    {
        var root = Path.Combine(Path.GetTempPath(), "BinTrackerTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var livePath = Path.Combine(root, "BinTracker.db");
            var copyPath = Path.Combine(root, "copy.db");
            File.WriteAllText(livePath, "same database bytes");
            File.Copy(livePath, copyPath);
            var installation = Guid.NewGuid();
            var live = new WindowsCommunicationCredentialScope(livePath, installation);
            var restarted = new WindowsCommunicationCredentialScope(livePath, installation);
            var copy = new WindowsCommunicationCredentialScope(copyPath, installation);
            Assert.Equal(live.ScopeId, restarted.ScopeId);
            Assert.NotEqual(live.ScopeId, copy.ScopeId);

            var replacement = Path.Combine(root, "replacement.db");
            File.WriteAllText(replacement, "same database bytes");
            File.Move(replacement, livePath, overwrite: true);
            var restoredSamePath = new WindowsCommunicationCredentialScope(livePath, installation);
            Assert.NotEqual(live.ScopeId, restoredSamePath.ScopeId);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task Provider_selection_preserves_unavailable_and_none_choices_without_fallback()
    {
        var gateway = Gateway(new QueueHandler(), new MemoryVault(), new FakeGoogleAuthorizer());

        var none = await gateway.GetStatusAsync(CommunicationChannel.Email,
            CommunicationEmailProviderKind.None, CommunicationSmsProviderKind.None);
        var google = await gateway.GetStatusAsync(CommunicationChannel.Email,
            CommunicationEmailProviderKind.GmailApi, CommunicationSmsProviderKind.None);
        var graph = await gateway.GetStatusAsync(CommunicationChannel.Email,
            CommunicationEmailProviderKind.MicrosoftGraph, CommunicationSmsProviderKind.None);
        var smtp = await gateway.GetStatusAsync(CommunicationChannel.Email,
            CommunicationEmailProviderKind.SecureSmtp, CommunicationSmsProviderKind.None);
        var texto = await gateway.GetStatusAsync(CommunicationChannel.Sms,
            CommunicationEmailProviderKind.None, CommunicationSmsProviderKind.Texto);

        Assert.False(none.IsConfigured);
        Assert.Contains("None", none.StatusText);
        Assert.False(google.IsConfigured);
        Assert.Contains("Authorization required", google.StatusText);
        Assert.False(graph.IsConfigured);
        Assert.Contains("unavailable", graph.StatusText);
        Assert.False(smtp.IsConfigured);
        Assert.Contains("unavailable", smtp.StatusText);
        Assert.False(texto.IsConfigured);
        Assert.Contains("Configuration required", texto.StatusText);
    }

    [Fact]
    public async Task Texto_verification_and_send_use_bearer_contract_without_exposing_secret()
    {
        var handler = new QueueHandler(
            Json(HttpStatusCode.OK, "{\"credits_remaining\":10}"),
            Json(HttpStatusCode.OK, "{\"message_id\":\"texto-accepted-1\",\"credits_used\":1}"));
        var vault = new MemoryVault();
        var gateway = Gateway(handler, vault, new FakeGoogleAuthorizer());
        const string apiKey = "txt_test_secret_value";

        var configured = await gateway.ConfigureTextoAsync(new(apiKey, "BinTracker"), _ => Task.CompletedTask);
        Assert.True(configured.IsConfigured);
        Assert.True(configured.IsVerified);
        Assert.Equal("BinTracker", configured.Sender);
        Assert.DoesNotContain(apiKey, JsonSerializer.Serialize(configured));
        var verification = handler.Requests[0];
        Assert.Equal(HttpMethod.Get, verification.Method);
        Assert.Equal("https://api.texto.com.au/balance", verification.Uri);
        Assert.Equal($"Bearer {apiKey}", verification.Authorization);

        var result = await gateway.SubmitAsync(configured,
            new(Guid.NewGuid(), CommunicationChannel.Sms, "BinTracker", "+61412345678",
                string.Empty, "TEST — BinTracker SMS setup. No customer data. No action required."));

        Assert.Equal(CommunicationTestOutcome.Accepted, result.Outcome);
        Assert.Equal("texto-accepted-1", result.ProviderReference);
        Assert.Contains("not yet observed", result.Diagnostic);
        var send = handler.Requests[1];
        Assert.Equal(HttpMethod.Post, send.Method);
        Assert.Equal("https://api.texto.com.au/send", send.Uri);
        Assert.Equal($"Bearer {apiKey}", send.Authorization);
        using var body = JsonDocument.Parse(send.Body!);
        Assert.Equal("+61412345678", body.RootElement.GetProperty("to").GetString());
        Assert.Equal("BinTracker", body.RootElement.GetProperty("sender").GetString());
        Assert.Contains("No customer data", body.RootElement.GetProperty("message").GetString());
    }

    [Theory]
    [InlineData(400, CommunicationTestOutcome.Failed)]
    [InlineData(401, CommunicationTestOutcome.Failed)]
    [InlineData(402, CommunicationTestOutcome.Failed)]
    [InlineData(408, CommunicationTestOutcome.Uncertain)]
    [InlineData(422, CommunicationTestOutcome.Failed)]
    [InlineData(429, CommunicationTestOutcome.Failed)]
    [InlineData(500, CommunicationTestOutcome.Uncertain)]
    [InlineData(503, CommunicationTestOutcome.Uncertain)]
    public async Task Texto_http_outcomes_are_classified_without_retry(
        int statusCode, CommunicationTestOutcome expected)
    {
        var sendResponse = Json((HttpStatusCode)statusCode, "{\"error\":\"provider diagnostic\"}");
        if (statusCode == 429) sendResponse.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromSeconds(30));
        var handler = new QueueHandler(Json(HttpStatusCode.OK, "{}"), sendResponse);
        var gateway = Gateway(handler, new MemoryVault(), new FakeGoogleAuthorizer());
        var configured = await gateway.ConfigureTextoAsync(new("txt_secret", "BinTracker"), _ => Task.CompletedTask);

        var result = await gateway.SubmitAsync(configured,
            new(Guid.NewGuid(), CommunicationChannel.Sms, "BinTracker", "+61412345678",
                string.Empty, "fixed test"));

        Assert.Equal(expected, result.Outcome);
        Assert.Equal(2, handler.Requests.Count);
        if (statusCode == 429) Assert.NotNull(result.BackoffUntilUtc);
    }

    [Fact]
    public async Task Texto_lost_response_is_uncertain_and_not_retried_by_adapter()
    {
        var handler = new QueueHandler(Json(HttpStatusCode.OK, "{}"),
            new HttpRequestException("simulated lost response"));
        var gateway = Gateway(handler, new MemoryVault(), new FakeGoogleAuthorizer());
        var configured = await gateway.ConfigureTextoAsync(new("txt_secret", "BinTracker"), _ => Task.CompletedTask);

        var result = await gateway.SubmitAsync(configured,
            new(Guid.NewGuid(), CommunicationChannel.Sms, "BinTracker", "+61412345678",
                string.Empty, "fixed test"));

        Assert.Equal(CommunicationTestOutcome.Uncertain, result.Outcome);
        Assert.Equal(2, handler.Requests.Count);
    }

    [Fact]
    public async Task Gmail_refresh_and_send_use_saved_authorization_and_return_acceptance_only()
    {
        var handler = new QueueHandler(
            Json(HttpStatusCode.OK, "{\"access_token\":\"access-token\",\"token_type\":\"Bearer\"}"),
            Json(HttpStatusCode.OK, "{\"id\":\"gmail-message-1\",\"threadId\":\"thread-1\"}"));
        var vault = new MemoryVault();
        var authorizer = new FakeGoogleAuthorizer();
        var gateway = Gateway(handler, vault, authorizer);
        var configured = await gateway.ConfigureGoogleWorkspaceAsync(new(
            "desktop-client.apps.googleusercontent.com", "client-secret", "sender@example.test", "Bin Tracker"),
            _ => Task.CompletedTask);
        Assert.True(configured.IsVerified);
        Assert.DoesNotContain("client-secret", JsonSerializer.Serialize(configured));

        var operation = Guid.NewGuid();
        var result = await gateway.SubmitAsync(configured,
            new(operation, CommunicationChannel.Email, configured.Sender, "jack@example.test",
                "BinTracker communications test", "TEST MESSAGE — No customer data."));

        Assert.Equal(CommunicationTestOutcome.Accepted, result.Outcome);
        Assert.Equal("gmail-message-1", result.ProviderReference);
        Assert.Contains("not yet observed", result.Diagnostic);
        Assert.Equal(2, handler.Requests.Count);
        Assert.Equal("https://oauth2.googleapis.com/token", handler.Requests[0].Uri);
        Assert.Contains("refresh_token=refresh-token", handler.Requests[0].Body);
        Assert.Contains("client_secret=client-secret", handler.Requests[0].Body);
        Assert.Equal("Bearer access-token", handler.Requests[1].Authorization);
        using var envelope = JsonDocument.Parse(handler.Requests[1].Body!);
        var mime = Encoding.UTF8.GetString(Base64UrlDecode(envelope.RootElement.GetProperty("raw").GetString()!));
        Assert.Contains("From: =?UTF-8?B?", mime);
        Assert.Contains("<sender@example.test>", mime);
        Assert.Contains("To: jack@example.test", mime);
        Assert.Contains($"Message-ID: <bintracker-test-{operation:N}@example.test>", mime);
        Assert.Contains("Content-Transfer-Encoding: base64", mime);
    }

    [Theory]
    [InlineData(400, CommunicationTestOutcome.Failed)]
    [InlineData(403, CommunicationTestOutcome.Failed)]
    [InlineData(408, CommunicationTestOutcome.Uncertain)]
    [InlineData(429, CommunicationTestOutcome.Failed)]
    [InlineData(500, CommunicationTestOutcome.Uncertain)]
    [InlineData(503, CommunicationTestOutcome.Uncertain)]
    public async Task Gmail_send_http_outcomes_are_classified_without_retry(
        int statusCode, CommunicationTestOutcome expected)
    {
        var handler = new QueueHandler(
            Json(HttpStatusCode.OK, "{\"access_token\":\"access-token\"}"),
            Json((HttpStatusCode)statusCode, "{\"error\":{\"message\":\"provider diagnostic\"}}"));
        var gateway = Gateway(handler, new MemoryVault(), new FakeGoogleAuthorizer());
        var configured = await gateway.ConfigureGoogleWorkspaceAsync(new(
            "client", "secret", "sender@example.test", string.Empty), _ => Task.CompletedTask);

        var result = await gateway.SubmitAsync(configured,
            new(Guid.NewGuid(), CommunicationChannel.Email, configured.Sender, "jack@example.test",
                "test", "fixed test"));

        Assert.Equal(expected, result.Outcome);
        Assert.Equal(2, handler.Requests.Count);
    }

    [Fact]
    public async Task Gmail_documented_rate_limit_reason_records_backoff_without_retry()
    {
        var handler = new QueueHandler(
            Json(HttpStatusCode.OK, "{\"access_token\":\"access-token\"}"),
            Json(HttpStatusCode.Forbidden,
                "{\"error\":{\"errors\":[{\"reason\":\"userRateLimitExceeded\"}]}}"));
        var gateway = Gateway(handler, new MemoryVault(), new FakeGoogleAuthorizer());
        var configured = await gateway.ConfigureGoogleWorkspaceAsync(new(
            "client", "secret", "sender@example.test", string.Empty), _ => Task.CompletedTask);

        var result = await gateway.SubmitAsync(configured,
            new(Guid.NewGuid(), CommunicationChannel.Email, configured.Sender, "jack@example.test",
                "test", "fixed test"));

        Assert.Equal(CommunicationTestOutcome.Failed, result.Outcome);
        Assert.NotNull(result.BackoffUntilUtc);
        Assert.Equal(2, handler.Requests.Count);
    }

    [Theory]
    [InlineData(403, "gmail.googleapis.com", true)]
    [InlineData(403, "other.googleapis.com", false)]
    [InlineData(400, "gmail.googleapis.com", false)]
    public async Task Gmail_disabled_guidance_requires_an_explicit_gmail_service_error(int status, string service, bool disabled)
    {
        var handler = new QueueHandler(
            Json(HttpStatusCode.OK, """{"access_token":"access-token"}"""),
            Json((HttpStatusCode)status, $$$"""
                {"error":{"details":[{"@type":"type.googleapis.com/google.rpc.ErrorInfo","domain":"googleapis.com",
                "reason":"SERVICE_DISABLED","metadata":{"service":"{{{service}}}"}}]}}
                """));
        var gateway = Gateway(handler, new MemoryVault(), new FakeGoogleAuthorizer());
        var configured = await gateway.ConfigureGoogleWorkspaceAsync(new(
            "client", "secret", "sender@example.test", string.Empty), _ => Task.CompletedTask);
        var result = await gateway.SubmitAsync(configured, new(Guid.NewGuid(), CommunicationChannel.Email,
            configured.Sender, "operator@example.test", "test", "fixed test"));
        Assert.Equal(CommunicationTestOutcome.Failed, result.Outcome);
        Assert.Equal(disabled, result.Diagnostic?.Contains("same Google Cloud project as the OAuth client", StringComparison.Ordinal));
        Assert.Equal(2, handler.Requests.Count);
    }

    private static WindowsCommunicationProviderGateway Gateway(
        QueueHandler handler, MemoryVault vault, FakeGoogleAuthorizer authorizer) =>
        new(new HttpClient(handler), vault, authorizer, new FakeScope("primary-environment"));

    private static HttpResponseMessage Json(HttpStatusCode status, string json) => new(status)
    {
        Content = new StringContent(json, Encoding.UTF8, "application/json")
    };

    private static byte[] Base64UrlDecode(string value)
    {
        var padded = value.Replace('-', '+').Replace('_', '/');
        padded += new string('=', (4 - padded.Length % 4) % 4);
        return Convert.FromBase64String(padded);
    }

    private sealed class MemoryVault : ICommunicationCredentialVault
    {
        private readonly Dictionary<string, string> values = new(StringComparer.Ordinal);
        internal int WriteCount { get; private set; }
        internal IReadOnlyCollection<string> Targets => values.Keys;
        public Task<string?> ReadAsync(string target, CancellationToken cancellationToken = default) =>
            Task.FromResult(values.GetValueOrDefault(target));
        public Task WriteAsync(string target, string payload, CancellationToken cancellationToken = default)
        {
            values[target] = payload;
            WriteCount++;
            return Task.CompletedTask;
        }
        public Task DeleteAsync(string target, CancellationToken cancellationToken = default)
        {
            values.Remove(target);
            return Task.CompletedTask;
        }
    }

    private sealed class FakeGoogleAuthorizer : IGoogleWorkspaceAuthorizer
    {
        public Task<GoogleWorkspaceCredential> AuthorizeAsync(
            GoogleWorkspaceConnectionInput input, long revision,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(new GoogleWorkspaceCredential(2, revision, input.ClientId,
                input.ClientSecret, "refresh-token", Guid.NewGuid(), input.SenderEmail,
                input.SenderDisplayName, new DateTime(2026, 12, 8, 0, 0, 0, DateTimeKind.Utc)));
    }

    private sealed record FakeScope(string ScopeId) : ICommunicationCredentialScope;

    private sealed class FakeGoogleFlow : IGoogleDesktopAuthorizationFlow
    {
        internal string Scope { get; private set; } = string.Empty;
        public Task<GoogleAuthorizationGrant> ReceiveAsync(
            string clientId, string sender, string scope, CancellationToken cancellationToken = default)
        {
            Scope = scope;
            return Task.FromResult(new GoogleAuthorizationGrant("authorization-code", "verifier", "http://127.0.0.1:12345/"));
        }
    }

    private sealed class QueueHandler(params object[] responses) : HttpMessageHandler
    {
        private readonly Queue<object> responses = new(responses);
        internal List<RequestSnapshot> Requests { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add(new(request.Method, request.RequestUri!.ToString(),
                request.Headers.Authorization?.ToString(),
                request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken)));
            if (responses.Count == 0) throw new InvalidOperationException("No fake provider response remains.");
            var response = responses.Dequeue();
            return response is Exception exception ? throw exception : (HttpResponseMessage)response;
        }
    }

    private sealed record RequestSnapshot(HttpMethod Method, string Uri, string? Authorization, string? Body);
}
