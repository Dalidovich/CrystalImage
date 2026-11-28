using System.Net;
using System.Net.Sockets;

namespace CrystalImage.Server.Infrastructure;

public static class PortAvailability
{
    public static string? DescribeConflict(int port)
    {
        return IsFree(IPAddress.Any, port)
            ? null
            : $"Error: port {port} is already in use. Close the other program or pass a different port, for example --port {port + 1}.";
    }

    public static bool IsFree(IPAddress address, int port)
    {
        try
        {
            using var socket = new Socket(address.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
            socket.ExclusiveAddressUse = true;
            socket.Bind(new IPEndPoint(address, port));
            return true;
        }
        catch (SocketException)
        {
            return false;
        }
    }
}
