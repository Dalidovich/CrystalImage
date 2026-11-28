using System.Net;

namespace CrystalImage.Server.Infrastructure;

public sealed record NetworkSelection(IPAddress PrimaryAddress, IReadOnlyList<IPAddress> OtherAddresses, IReadOnlyList<IPAddress> AllAddresses);
