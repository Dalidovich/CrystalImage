namespace CrystalImage.Server.Infrastructure;

public static class PortablePaths
{
    public static string AppRoot => AppContext.BaseDirectory;

    public static string CertificateFile => Path.Combine(AppRoot, "cert.pfx");
}
