namespace CrystalImage.Server.Infrastructure;

public sealed class EmbeddedPdfJs
{
    public const string ContentType = "text/javascript; charset=utf-8";

    private static readonly string[] FileNames = ["pdf.min.mjs", "pdf.worker.min.mjs"];

    private readonly Dictionary<string, byte[]> files =
        FileNames.ToDictionary(name => name, name => EmbeddedResource.Load($"pdfjs/{name}"), StringComparer.Ordinal);

    public bool TryGet(string fileName, out ReadOnlyMemory<byte> content)
    {
        if (files.TryGetValue(fileName, out var bytes))
        {
            content = bytes;
            return true;
        }

        content = default;
        return false;
    }
}
