using System.Net;

namespace atlas.core.models;

public record HostAvailabilityResponse(
    string IpAddress,
    bool IsAvailable,
    TimeSpan? RoundTripTime,
    string? ErrorMessage
);