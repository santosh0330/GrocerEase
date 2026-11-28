using System.Net;
using System.Net.Sockets;

namespace GrocerEase.Api.RateLimiting;

/// <summary>
/// Generates a partition key used to identify clients for rate limiting.
/// IPv4 addresses are grouped individually, while IPv6 addresses are grouped
/// by their /64 network prefix.
/// </summary>
public static class ClientPartitionKey
{
    /// <summary>
    /// Shared partition for requests without a remote IP address.
    /// Requests using this key are rate limited together.
    /// </summary>
    public const string Unknown = "unknown";

    private const int Ipv6PrefixLength = 64;
    private const int Ipv6AddressLength = 16;
    private const int Ipv6PrefixByteLength = Ipv6PrefixLength / 8;

    public static string For(IPAddress? address)
    {
        if (address is null)
        {
            return Unknown;
        }

        // Normalize IPv4-mapped IPv6 addresses.
        if (address.IsIPv4MappedToIPv6)
        {
            address = address.MapToIPv4();
        }

        if (address.AddressFamily != AddressFamily.InterNetworkV6)
        {
            return address.ToString();
        }

        // Group IPv6 clients by their /64 network prefix.
        var bytes = address.GetAddressBytes();

        Array.Clear(
            bytes,
            Ipv6PrefixByteLength,
            Ipv6AddressLength - Ipv6PrefixByteLength);

        return $"{new IPAddress(bytes)}/{Ipv6PrefixLength}";
    }
}
