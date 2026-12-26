using atlas.core.models;
using System.Net;

namespace atlas.core.interfaces;

public interface IHostAvailabilityChecker
{
    Task<HostAvailabilityResponse> CheckHostAvailabilityWithICMPAsync(IPAddress ipAddress, CancellationToken cancellationToken);
}