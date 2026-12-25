using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Runtime.Versioning;

namespace Mythetech.Framework.Test.Infrastructure.Mcp;

/// <summary>
/// Hands out ports for tests that need to know a port in advance. The net10.0 and net11.0 runs share a machine, so a
/// fixed port in one is taken by the other.
/// </summary>
[UnsupportedOSPlatform("browser")]
internal static class TestPorts
{
    private const int BlockSize = 16;

    // Below the range any OS picks from for outgoing connections, which could otherwise take a port mid-test.
    private const int First = 20000;
    private const int Last = 32000;

    // Never released, so a block stays claimed until the process ends.
    private static readonly ConcurrentBag<TcpListener> Claims = [];

    /// <summary>
    /// Returns the first of 15 consecutive free ports that no other test uses, in this process or another.
    /// </summary>
    public static int Reserve()
    {
        for (var block = First; block < Last; block += BlockSize)
        {
            if (!TryClaim(block + BlockSize - 1))
            {
                continue;
            }

            if (Enumerable.Range(block, BlockSize - 1).All(IsFree))
            {
                return block;
            }
        }

        throw new InvalidOperationException($"No free block of ports between {First} and {Last}");
    }

    // Holding a block's last port open is the claim: the OS gives it to one process, and frees it if that process dies.
    private static bool TryClaim(int port)
    {
        var claim = new TcpListener(IPAddress.Loopback, port) { ExclusiveAddressUse = true };
        try
        {
            claim.Start();
        }
        catch (SocketException)
        {
            claim.Dispose();
            return false;
        }

        Claims.Add(claim);
        return true;
    }

    private static bool IsFree(int port)
    {
        using var listener = new HttpListener();
        listener.Prefixes.Add($"http://localhost:{port}/");
        try
        {
            listener.Start();
            return true;
        }
        catch (HttpListenerException)
        {
            return false;
        }
    }
}
