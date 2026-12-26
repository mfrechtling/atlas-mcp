using System.Net;

namespace atlas.core.models;

public record HostAvailabilityResponse(
    IPAddress Address,
    bool IsAvailable,
    TimeSpan? RoundTripTime,
    string? ErrorMessage
);