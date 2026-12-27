using Atlas.Core.Models;
using System.Net;

namespace Atlas.Core.Interfaces;

public interface IHostAvailabilityChecker
{
    Task<HostAvailabilityResponse> CheckHostAvailabilityWithICMPAsync(IPAddress ipAddress, CancellationToken cancellationToken);
}