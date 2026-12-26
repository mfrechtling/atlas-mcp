using atlas.core.interfaces;
using atlas.core.models;
using atlas.network.diagnostics;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Net;

namespace atlas.mcp.tools;

[McpServerToolType]
public class NetworkTool
{
    private readonly IHostAvailabilityChecker _hostAvailabilityChecker;

    public NetworkTool(IHostAvailabilityChecker? hostAvailabilityChecker = null)
    {
        _hostAvailabilityChecker = hostAvailabilityChecker ?? new HostAvailabilityChecker();
    }
    
    [McpServerTool(Name = "check_host_availability_async", UseStructuredContent = true)]
    [Description("Checks the availability of a host by its IP address asynchronously.")]
    public async Task<HostAvailabilityResponse> CheckHostAvailabilityWithICMPAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        if (!IPAddress.TryParse(ipAddress, out _))
        {
            throw new ArgumentException("Invalid IP address format.", nameof(ipAddress));
        }
        return await _hostAvailabilityChecker.CheckHostAvailabilityWithICMPAsync(IPAddress.Parse(ipAddress), cancellationToken);
    }
}