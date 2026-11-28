using System.Net;
using CrystalImage.Server.Infrastructure;
using CrystalImage.Server.Terminal;

namespace CrystalImage.Server.Extensions;

public static class WebApplicationBuilderExtensions
{
    public static WebApplicationBuilder ConfigureCrystalImage(
        this WebApplicationBuilder builder,
        ServerOptions options,
        NetworkSelection network,
        CertificateProvider certificates)
    {
        builder.Logging.ClearProviders();
        builder.Logging.AddSimpleConsole(logging => logging.SingleLine = true);
        builder.Logging.SetMinimumLevel(LogLevel.Warning);
        builder.Logging.AddFilter("Microsoft.AspNetCore.Server.Kestrel", LogLevel.Error);

        builder.WebHost.ConfigureKestrel(kestrel =>
        {
            kestrel.AddServerHeader = false;
            kestrel.Listen(IPAddress.Any, options.Port, listen => listen.UseHttps(certificates.Certificate));
        });

        builder.Services.AddSingleton<EmbeddedIndexPage>();
        builder.Services.AddSingleton<EmbeddedPdfJs>();
        builder.Services.AddSingleton(new ConsolePresenter(network, options));
        return builder;
    }
}
