using System.Text;
using CrystalImage.Server.Extensions;
using CrystalImage.Server.Infrastructure;
using CrystalImage.Server.Terminal;

namespace CrystalImage.Server;

public class Program
{
    public static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        if (!ServerOptions.TryParse(args, out var options, out var optionsError))
        {
            await Console.Error.WriteLineAsync(optionsError);
            Environment.ExitCode = 1;
            return;
        }

        var portConflict = PortAvailability.DescribeConflict(options.Port);
        if (portConflict is not null)
        {
            await Console.Error.WriteLineAsync(portConflict);
            Environment.ExitCode = 1;
            return;
        }

        var network = LanAddressResolver.Resolve(null);
        using var certificates = CertificateProvider.Create(network);

        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ContentRootPath = PortablePaths.AppRoot,
            EnvironmentName = Environments.Production
        });
        builder.ConfigureCrystalImage(options, network, certificates);

        await using var app = builder.Build();
        app.UseCrystalImage();

        if (!await app.TryStartAsync())
        {
            Environment.ExitCode = 1;
            return;
        }

        app.Services.GetRequiredService<ConsolePresenter>().PrintStartup();
        await app.WaitForShutdownAsync();
    }
}
