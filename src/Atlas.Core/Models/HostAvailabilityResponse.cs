using System.Net;

namespace Atlas.Core.Models;

public record HostAvailabilityResponse(
    string IpAddress,
    bool IsAvailable,
    TimeSpan? RoundTripTime,
    string? ErrorMessage
);