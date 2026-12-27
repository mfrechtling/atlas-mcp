using Atlas.Core.Models;
using Atlas.Mcp.Tools;
using Atlas.Core.Interfaces;
using Moq;

namespace Atlas.Mcp.Tests.Unit;

[TestFixture]
public class NetworkToolTests
{
    private NetworkTool _networkTool;
    private Mock<IHostAvailabilityChecker> _hostAvailabilityChecker;

    [SetUp]
    public void Setup()
    {
        _hostAvailabilityChecker = new Mock<IHostAvailabilityChecker>();
        _networkTool = new NetworkTool(_hostAvailabilityChecker.Object);
    }

    [Test]
    public void CheckHostAvailabilityWithICMPAsync_ReturnsValidResponse()
    {
        _hostAvailabilityChecker.Setup(x => x.CheckHostAvailabilityWithICMPAsync(It.IsAny<System.Net.IPAddress>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new HostAvailabilityResponse(
                System.Net.IPAddress.Loopback.ToString(),
                true,
                TimeSpan.FromMilliseconds(100),
                null
            ));
        var response = _networkTool.CheckHostAvailabilityWithICMPAsync("127.0.0.1", default).Result;
        Assert.Multiple(() =>
        {
            Assert.IsNotNull(response);
            Assert.AreEqual(System.Net.IPAddress.Loopback.ToString(), response.IpAddress);
            Assert.IsTrue(response.IsAvailable);
            Assert.AreEqual(TimeSpan.FromMilliseconds(100), response.RoundTripTime);
            Assert.IsNull(response.ErrorMessage);
        });
    }

    [Test]
    public async Task CheckHostAvailabilityWithICMPAsync_RespectsCancellationToken()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        _hostAvailabilityChecker.Setup(x => x.CheckHostAvailabilityWithICMPAsync(It.IsAny<System.Net.IPAddress>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new OperationCanceledException());
        await Assert.ThrowsAsync<OperationCanceledException>(async () =>
        {
            await _networkTool.CheckHostAvailabilityWithICMPAsync("127.0.0.1", cts.Token);
        });
    }

    [Test]
    public async Task CheckHostAvailabilityWithICMPAsync_InvalidIPAddress_ThrowsFormatException()
    {
        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await _networkTool.CheckHostAvailabilityWithICMPAsync("invalid_ip", default);
        });
    }
}