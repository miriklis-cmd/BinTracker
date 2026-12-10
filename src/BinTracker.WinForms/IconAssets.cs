using System.Reflection;

namespace BinTracker.WinForms;

/// <summary>
/// Provides self-contained WinForms artwork from embedded assets.
/// </summary>
internal static class IconAssets
{
    private static readonly Dictionary<string, Image> Cache = new(StringComparer.OrdinalIgnoreCase);

    public static Image Get(string name)
    {
        if (Cache.TryGetValue(name, out var cached))
            return cached;

        var assembly = Assembly.GetExecutingAssembly();
        var resourceName = $"BinTracker.WinForms.Assets.{name}.png";

        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded icon '{name}' was not found.");

        using var source = Image.FromStream(stream);
        var image = new Bitmap(source);
        Cache[name] = image;
        return image;
    }
}
