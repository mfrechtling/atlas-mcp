using atlas.network.diagnostics;
using System.Net;

namespace atlas.network.tests.unit;


[TestFixture]
public class HostAvailabilityCheckerTests
{
    private HostAvailabilityChecker _checker;

    [SetUp]
    public void Setup()
    {
        _checker = new HostAvailabilityChecker();
    }

    [Test]
    public async Task CheckHostAvailabilityWithICMPAsync_ShouldRespectCancellationTokenAsync()
    {
        var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAsync<OperationCanceledException>(async () =>
        {
            await _checker.CheckHostAvailabilityWithICMPAsync(IPAddress.Loopback, cts.Token);
        });
    }

    [Test]
    public async Task CheckHostAvailabilityWithICMPAsync_ShouldReturnValidResponseAsync()
    {
        var response = await _checker.CheckHostAvailabilityWithICMPAsync(IPAddress.Loopback, default);
        Assert.IsNotNull(response);
        Assert.Multiple(() =>
        {
            Assert.AreEqual(IPAddress.Loopback, response.Address);
            Assert.IsTrue(response.IsAvailable);
            Assert.That(response.RoundTripTime, Is.GreaterThanOrEqualTo(TimeSpan.Zero)); 
            Assert.IsNull(response.ErrorMessage);
        });
    }

    [Test]
    public async Task CheckHostAvailabilityWithICMPAsync_ShouldReturnUnavailableResponseForInvalidIPAddressAsync()
    {
        var response = await _checker.CheckHostAvailabilityWithICMPAsync(IPAddress.Parse("192.0.2.1"), default);
        Assert.IsNotNull(response);
        Assert.Multiple(() =>
        {
            Assert.AreEqual(IPAddress.Parse("192.0.2.1"), response.Address);
            Assert.IsFalse(response.IsAvailable);
            Assert.AreEqual(TimeSpan.Zero, response.RoundTripTime);
            Assert.IsNotNull(response.ErrorMessage);
        });
    }
}