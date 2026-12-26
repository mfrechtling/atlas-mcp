namespace atlas.core.models;

public record StatusResponse(
    string Status, 
    string ServerName, 
    string ServerVersion, 
    DateTimeOffset TimeStampUtc, 
    TimeSpan Uptime, 
    string Hostname, 
    string Framework
);