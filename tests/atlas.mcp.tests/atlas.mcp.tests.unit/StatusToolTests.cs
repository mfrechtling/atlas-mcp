using atlas.mcp.tools;

namespace atlas.mcp.tests.unit;

[TestFixture]
public class StatusToolTests
{

    private StatusTool _statusTool = null!;
    [SetUp]
    public void Setup()
    {
        _statusTool = new StatusTool();
    }

    [Test]
    public void GetStatusAsync_ReturnsHealthyStatusAndRuntimeDetails()
    {
        var statusResponse = _statusTool.GetStatusAsync().Result;

        Assert.Multiple(() =>
        {
            Assert.That(statusResponse.Status, Is.EqualTo("ok"));
            Assert.That(statusResponse.ServerName, Is.Not.Null.And.Not.Empty);
            Assert.That(statusResponse.ServerVersion, Is.Not.Null.And.Not.Empty);
            Assert.That(statusResponse.TimeStampUtc, Is.Not.EqualTo(default(DateTimeOffset)));
            Assert.That(statusResponse.Uptime, Is.GreaterThan(TimeSpan.Zero));
            Assert.That(statusResponse.Hostname, Is.Not.Null.And.Not.Empty);
            Assert.That(statusResponse.Framework, Is.Not.Null.And.Not.Empty);
        });
    }
}
