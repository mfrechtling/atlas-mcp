using Atlas.Core.Interfaces;
using Atlas.Core.Models;
using System.Net;
using System.Net.NetworkInformation;

namespace Atlas.Network.Diagnostics;

public class HostAvailabilityChecker : IHostAvailabilityChecker
{
    public async Task<HostAvailabilityResponse> CheckHostAvailabilityWithICMPAsync(IPAddress ipAddress, CancellationToken cancellationToken)
    {
        using var ping = new Ping();
        try
        {
            var reply = await ping.SendPingAsync(ipAddress, TimeSpan.FromSeconds(2), null, null, cancellationToken);
            return new HostAvailabilityResponse(
                ipAddress.ToString(),
                reply.Status == IPStatus.Success,
                reply.Status == IPStatus.Success ? TimeSpan.FromMilliseconds(reply.RoundtripTime) : TimeSpan.Zero,
                ErrorMessage: reply.Status == IPStatus.Success ? null : reply.Status.ToString()
            );
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (PingException ex)
        {
            return new HostAvailabilityResponse(
                IpAddress: ipAddress.ToString(),
                IsAvailable: false,
                RoundTripTime: TimeSpan.Zero,
                ErrorMessage: ex.Message
            );
        }
    }
}