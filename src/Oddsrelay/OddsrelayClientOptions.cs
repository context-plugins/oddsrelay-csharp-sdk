using System;
using System.Collections.Generic;
using Oddsrelay.Core.Authentication;
using Oddsrelay.Core.Configuration;
using Oddsrelay.Core.Hooks;
using Oddsrelay.Servers;

namespace Oddsrelay;

public class OddsrelayClientOptions
{
    public ServerEnvironment Environment { get; set; } = ServerEnvironment.Default();
    public RetryOptions Retry { get; set; } = new();
    public LoggingOptions Logging { get; set; } = new();
    public TimeProvider TimeProvider { get; set; } = TimeProvider.System;
    public ServerOptions Server { get; set; } = new();
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(100);
    /// <summary>
    /// Maximum time to wait for the next frame of a streaming (SSE) response before the stream is
    /// torn down with a timeout. Bounds only the wait for the server between frames, never the
    /// caller's own processing time. Set to <c>System.Threading.Timeout.InfiniteTimeSpan</c> to wait
    /// indefinitely.
    /// </summary>
    public TimeSpan StreamReadTimeout { get; set; } = TimeSpan.FromSeconds(60);
    public IReadOnlyList<SdkHook> Hooks { get; set; } = [];
    /// <summary>
    /// <c>Authorization: Bearer or_live_…</c>
    /// </summary>
    public string? BearerAuth { get; set; }
    public CredentialProvider<string>? BearerAuthProvider { get; set; }
    /// <summary>
    /// The same key in <c>x-api-key</c>.
    /// </summary>
    public string? ApiKeyHeader { get; set; }
    public CredentialProvider<string>? ApiKeyHeaderProvider { get; set; }
}
