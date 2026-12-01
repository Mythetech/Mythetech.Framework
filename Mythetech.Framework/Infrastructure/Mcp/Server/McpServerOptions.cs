namespace Mythetech.Framework.Infrastructure.Mcp.Server;

/// <summary>
/// Configuration options for the MCP server.
/// </summary>
public class McpServerOptions
{
    /// <summary>
    /// Server name reported in initialize response
    /// </summary>
    public string ServerName { get; set; } = "Mythetech.Framework";

    /// <summary>
    /// Server version reported in initialize response
    /// </summary>
    public string? ServerVersion { get; set; }

    /// <summary>
    /// MCP protocol version supported
    /// </summary>
    public string ProtocolVersion { get; set; } = "2024-11-05";

    /// <summary>
    /// Timeout for tool execution
    /// </summary>
    public TimeSpan ToolTimeout { get; set; } = TimeSpan.FromSeconds(60);

    /// <summary>
    /// How many requests the server handles at once, across all clients (default: 16).
    /// A slow tool call only holds up other requests once this many are in progress.
    /// Set to 1 to handle requests one at a time.
    /// </summary>
    public int MaxConcurrentRequests { get; set; } = 16;

    /// <summary>
    /// Enable HTTP transport for MCP server.
    /// When enabled, the server will listen on the configured HTTP endpoint.
    /// </summary>
    public bool HttpEnabled { get; set; } = false;

    /// <summary>
    /// Port for HTTP transport (default: 3333)
    /// </summary>
    public int HttpPort { get; set; } = 3333;

    /// <summary>
    /// Path for HTTP transport endpoint (default: "/mcp")
    /// </summary>
    public string HttpPath { get; set; } = "/mcp";

    /// <summary>
    /// Host to bind HTTP server to (default: "localhost").
    /// For security, this should always be localhost to prevent DNS rebinding attacks.
    /// </summary>
    public string HttpHost { get; set; } = "localhost";

    /// <summary>
    /// File holding the bearer token the HTTP transport requires, created on first start. On macOS and Linux it is
    /// owner-only; on Windows it takes the folder's permissions. When null (the default), the HTTP transport accepts requests without a token.
    /// </summary>
    public string? HttpTokenFilePath { get; set; }
}
