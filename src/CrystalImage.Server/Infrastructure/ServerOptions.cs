namespace CrystalImage.Server.Infrastructure;

public sealed record ServerOptions(int Port)
{
    public const int DefaultPort = 8443;

    public static bool TryParse(string[] args, out ServerOptions options, out string? error)
    {
        options = new ServerOptions(DefaultPort);
        error = null;

        var raw = FindPortArgument(args);
        if (raw is null)
        {
            return true;
        }

        if (!int.TryParse(raw, out var port) || port is < 1 or > 65535)
        {
            error = $"Error: invalid port \"{raw}\". Use a number from 1 to 65535.";
            return false;
        }

        options = new ServerOptions(port);
        return true;
    }

    private static string? FindPortArgument(string[] args)
    {
        for (var index = 0; index < args.Length; index++)
        {
            if (args[index] == "--port")
            {
                return index + 1 < args.Length ? args[index + 1] : string.Empty;
            }
        }

        return args.Length > 0 && !args[0].StartsWith("--", StringComparison.Ordinal) ? args[0] : null;
    }
}
