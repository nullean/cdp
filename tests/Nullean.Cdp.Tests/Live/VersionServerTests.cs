using AwesomeAssertions;

namespace Nullean.Cdp.Tests.Live;

public class VersionServerTests
{
	[Test]
	public async Task DisposingBeforeTheServerHasStartedDoesNotThrow()
	{
		// The listener starts on a pool thread: a dispose that wins that race used to surface an ObjectDisposedException.
		for (var i = 0; i < 500; i++)
		{
			var server = new VersionServer(_ => "1.0.0");
			var dispose = async () => await server.DisposeAsync();
			await dispose.Should().NotThrowAsync();
		}
	}
}
