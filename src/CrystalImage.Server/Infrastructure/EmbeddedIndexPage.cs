namespace CrystalImage.Server.Infrastructure;

public sealed class EmbeddedIndexPage
{
    private readonly byte[] content = EmbeddedResource.Load("index.html");

    public ReadOnlyMemory<byte> Content => content;
}
