using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.InteropServices;

namespace atlas.mcp.tools;

public record StatusResponse(
    string Status, 
    string ServerName, 
    string ServerVersion, 
    DateTimeOffset TimeStampUtc, 
    TimeSpan Uptime, 
    string Hostname, 
    string Framework
);

[McpServerToolType]
public class StatusTool
{
    private static readonly DateTimeOffset StartTimeUtc = DateTimeOffset.UtcNow;
    private readonly TimeProvider _timeProvider;

    public StatusTool(TimeProvider? timeProvider = null)
    {
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    static StatusTool()
    {
    }

    [McpServerTool(Name = "get_status_async", UseStructuredContent = true)]
    [Description("Returns the MCP server operational status, version, uptime, and runtime environment details")]
    public async Task<StatusResponse> GetStatusAsync()
    {
        var now = _timeProvider.GetUtcNow();
        var assembly = Assembly.GetEntryAssembly()?.GetName();

        return new StatusResponse(
            Status: "ok",
            ServerName: assembly?.Name ?? "Unknown",
            ServerVersion: assembly?.Version?.ToString() ?? "Unknown",
            TimeStampUtc: now,
            Uptime: now - StartTimeUtc,
            Hostname: Environment.MachineName,
            Framework: RuntimeInformation.FrameworkDescription
        );
    }
}