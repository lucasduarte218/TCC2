namespace OnTrack.Infrastructure.Exporting.PDF;

public static class BrandingAssets
{
    private static readonly Lazy<byte[]?> _logoBytes = new(() =>
    {
        const string resourceName = "OnTrack.Infrastructure.Images.vaivuado-logo.png";
        var asm = typeof(InvoicePdf).Assembly;

        using var stream = asm.GetManifestResourceStream(resourceName);
        if (stream == null)
            return null;

        using var ms = new MemoryStream();
        stream.CopyTo(ms);
        return ms.ToArray();
    });

    public static byte[]? LogoBytes => _logoBytes.Value;
}

