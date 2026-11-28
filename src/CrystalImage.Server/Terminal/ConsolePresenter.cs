using System.Net;
using CrystalImage.Server.Infrastructure;

namespace CrystalImage.Server.Terminal;

public sealed class ConsolePresenter(NetworkSelection network, ServerOptions options)
{
    public void PrintStartup()
    {
        var urls = BuildUrls();
        Console.WriteLine("CrystalImage is running. Open on your phone (same Wi-Fi):");
        foreach (var url in urls)
        {
            Console.WriteLine($"  {url}");
        }

        Console.WriteLine();
        foreach (var line in QrConsoleRenderer.Render(urls[0]))
        {
            Console.WriteLine($"  {line}");
        }

        Console.WriteLine();
        Console.WriteLine("The browser will warn once about the self-signed certificate. Accept it to continue.");
        Console.WriteLine("Press Ctrl+C to stop.");
    }

    private List<string> BuildUrls()
    {
        var addresses = new List<IPAddress> { network.PrimaryAddress };
        addresses.AddRange(network.OtherAddresses);
        return addresses.Select(address => $"https://{address}:{options.Port}/").ToList();
    }
}
