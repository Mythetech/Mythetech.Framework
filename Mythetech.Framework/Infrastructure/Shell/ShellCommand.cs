using System.Text;

namespace Mythetech.Framework.Infrastructure.Shell;

/// <summary>
/// Command specification for shell execution.
/// Immutable record with builder pattern for fluent API.
/// </summary>
public record ShellCommand
{
    /// <summary>
    /// The command or executable to run (e.g., "git", "dotnet", "npm").
    /// </summary>
    public required string Command { get; init; }

    private readonly string _arguments = string.Empty;
    private readonly IReadOnlyList<string>? _argumentList;

    /// <summary>
    /// Arguments to pass to the command as a single pre-quoted string.
    /// When the command runs through a shell, use <see cref="ShellQuoting"/> to escape user-supplied values. Without a shell,
    /// .NET splits the string by Windows rules on every platform, so <see cref="ShellQuoting"/>'s POSIX quotes don't apply there.
    /// Prefer <see cref="ArgumentList"/>, which needs no quoting.
    /// Cannot be combined with <see cref="ArgumentList"/>.
    /// </summary>
    public string Arguments
    {
        get => _arguments;
        init
        {
            if (!string.IsNullOrEmpty(value) && _argumentList is not null)
                throw new ArgumentException($"{nameof(Arguments)} cannot be set when {nameof(ArgumentList)} is set.", nameof(Arguments));
            _arguments = value;
        }
    }

    /// <summary>
    /// Arguments to pass to the command, one value per argument, exactly as the child process should receive them.
    /// The executor quotes each value (and <see cref="Command"/>) for the platform, so callers never quote.
    /// Cannot be combined with a non-empty <see cref="Arguments"/>.
    /// </summary>
    /// <remarks>
    /// On Windows, batch files (.cmd, .bat) run through cmd.exe, so the desktop executor refuses values
    /// containing characters cmd.exe would interpret. Launch the .exe directly where one exists.
    /// </remarks>
    public IReadOnlyList<string>? ArgumentList
    {
        get => _argumentList;
        init
        {
            if (value is not null && !string.IsNullOrEmpty(_arguments))
                throw new ArgumentException($"{nameof(ArgumentList)} cannot be set when {nameof(Arguments)} is set.", nameof(ArgumentList));
            _argumentList = value;
        }
    }

    /// <summary>
    /// Working directory for command execution.
    /// </summary>
    public string? WorkingDirectory { get; init; }

    /// <summary>
    /// Environment variables to set for the process.
    /// </summary>
    public IReadOnlyDictionary<string, string>? EnvironmentVariables { get; init; }

    /// <summary>
    /// Whether to wrap in platform shell for PATH resolution.
    /// <list type="bullet">
    /// <item>macOS: /bin/zsh -c with path_helper, brew shellenv, profile sourcing</item>
    /// <item>Linux: /bin/bash -c with profile sourcing</item>
    /// <item>Windows: Direct execution (shell wrapping provides no benefit)</item>
    /// </list>
    /// Default: true.
    /// </summary>
    public bool UseShell { get; init; } = true;

    /// <summary>
    /// Timeout for command execution. Default: no timeout.
    /// </summary>
    public TimeSpan? Timeout { get; init; }

    /// <summary>
    /// Whether the process leads its own process group (a new session on Unix, a job object on Windows),
    /// so everything it starts can be signalled and stopped as one. Default: false.
    /// </summary>
    /// <remarks>
    /// The group ends with the app's process, a crash included: on Windows its job closes with the app's last handle to it,
    /// and on macOS and Linux a watchdog outside the app's process tree kills it.
    /// The login shell wrapper <c>exec</c>s the command, so <see cref="Command"/> must be an executable,
    /// not a shell builtin or a compound line.
    /// Needs .NET 11 or later: on .NET 10 the desktop executor throws <see cref="PlatformNotSupportedException"/>
    /// before it starts the command.
    /// </remarks>
    public bool OwnProcessGroup { get; init; }

    /// <summary>
    /// The encoding of the command's stdout and stderr. Default: null, which reads UTF-8 on every platform.
    /// </summary>
    /// <remarks>
    /// Set it for a Windows program that writes in a legacy code page instead. .NET knows most of those only after
    /// <c>Encoding.RegisterProvider(CodePagesEncodingProvider.Instance)</c>.
    /// Input is always written as UTF-8 without a byte order mark; write bytes to <see cref="IShellProcess.StandardInput"/>
    /// for a program that reads anything else. The WebAssembly executor ignores this.
    /// </remarks>
    public Encoding? OutputEncoding { get; init; }

    /// <summary>
    /// Creates a new command with the specified arguments.
    /// </summary>
    public ShellCommand WithArguments(string args) => this with { Arguments = args };

    /// <summary>
    /// Creates a new command with the specified argument list. Values are passed verbatim; do not quote them.
    /// </summary>
    public ShellCommand WithArgumentList(params IEnumerable<string> args) => this with { ArgumentList = [.. args] };

    /// <summary>
    /// Creates a new command with the specified working directory.
    /// </summary>
    public ShellCommand WithWorkingDirectory(string dir) => this with { WorkingDirectory = dir };

    /// <summary>
    /// Creates a new command with the specified environment variables.
    /// </summary>
    public ShellCommand WithEnvironment(IReadOnlyDictionary<string, string> env) =>
        this with { EnvironmentVariables = env };

    /// <summary>
    /// Creates a new command with the specified timeout.
    /// </summary>
    public ShellCommand WithTimeout(TimeSpan timeout) => this with { Timeout = timeout };

    /// <summary>
    /// Creates a new command with shell wrapping disabled.
    /// Use when the command is already a full path or shell features aren't needed.
    /// </summary>
    public ShellCommand WithoutShell() => this with { UseShell = false };

    /// <summary>
    /// Creates a new command whose process leads its own process group.
    /// See <see cref="OwnProcessGroup"/>.
    /// </summary>
    public ShellCommand WithOwnProcessGroup() => this with { OwnProcessGroup = true };

    /// <summary>
    /// Creates a new command whose stdout and stderr are read with the specified encoding.
    /// See <see cref="OutputEncoding"/>.
    /// </summary>
    public ShellCommand WithOutputEncoding(Encoding encoding) => this with { OutputEncoding = encoding };
}
