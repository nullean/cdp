using System.Net;
using System.Net.Sockets;

namespace Nullean.Cdp.Tests.Live;

/// <summary>
/// Free local ports for the test servers. The probe is closed before a server binds, and a server may start late, so the
/// operating system can hand the same port to two servers that run in parallel: this never hands one out twice.
/// </summary>
internal static class TestPort
{
	private static readonly HashSet<int> Taken = [];

	public static int Free()
	{
		while (true)
		{
			using var probe = new TcpListener(IPAddress.Loopback, 0);
			probe.Start();
			var port = ((IPEndPoint)probe.LocalEndpoint).Port;
			lock (Taken)
			{
				if (Taken.Add(port))
					return port;
			}
		}
	}
}
