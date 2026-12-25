using System.Text;
using Mythetech.Framework.Desktop.Services;
using Mythetech.Framework.Infrastructure.Shell;
using Shouldly;

namespace Mythetech.Framework.Test.Infrastructure.Shell;

/// <summary>
/// Pins the encodings of a command's redirected streams, which .NET otherwise takes from the system code page on Windows.
/// </summary>
public class ShellExecutorEncodingTests
{
    private static readonly ShellCommand Command = new ShellCommand { Command = "tool" }.WithArgumentList("--flag");

    private readonly ShellExecutor _executor = new();

    [Theory(DisplayName = "CreateProcessStartInfo_NoEncodingChosen_ReadsOutputAsUtf8")]
    [InlineData(true)]
    [InlineData(false)]
    public void CreateProcessStartInfo_NoEncodingChosen_ReadsOutputAsUtf8(bool useShell)
    {
        var startInfo = _executor.CreateProcessStartInfo(Command with { UseShell = useShell });

        startInfo.StandardOutputEncoding.ShouldNotBeNull().CodePage.ShouldBe(Encoding.UTF8.CodePage);
        startInfo.StandardErrorEncoding.ShouldNotBeNull().CodePage.ShouldBe(Encoding.UTF8.CodePage);
    }

    [Fact(DisplayName = "CreateProcessStartInfo_WritableInput_WritesUtf8WithoutAByteOrderMark")]
    public void CreateProcessStartInfo_WritableInput_WritesUtf8WithoutAByteOrderMark()
    {
        var encoding = _executor.CreateProcessStartInfo(Command, redirectInput: true).StandardInputEncoding.ShouldNotBeNull();

        encoding.CodePage.ShouldBe(Encoding.UTF8.CodePage);
        encoding.GetPreamble().ShouldBeEmpty();
    }

    // Process.Start refuses an input encoding when stdin is not redirected.
    [Fact(DisplayName = "CreateProcessStartInfo_InputNotRedirected_SetsNoInputEncoding")]
    public void CreateProcessStartInfo_InputNotRedirected_SetsNoInputEncoding()
    {
        _executor.CreateProcessStartInfo(Command).StandardInputEncoding.ShouldBeNull();
    }

    [Fact(DisplayName = "CreateProcessStartInfo_OutputEncodingChosen_ReadsOutputWithItAndStillWritesUtf8")]
    public void CreateProcessStartInfo_OutputEncodingChosen_ReadsOutputWithItAndStillWritesUtf8()
    {
        var startInfo = _executor.CreateProcessStartInfo(Command.WithOutputEncoding(Encoding.Latin1), redirectInput: true);

        startInfo.StandardOutputEncoding.ShouldBe(Encoding.Latin1);
        startInfo.StandardErrorEncoding.ShouldBe(Encoding.Latin1);
        startInfo.StandardInputEncoding.ShouldNotBeNull().CodePage.ShouldBe(Encoding.UTF8.CodePage);
    }

    [Fact(DisplayName = "ExecuteAsync_CommandWritesLatin1_ReadsItWithTheChosenEncoding")]
    public async Task ExecuteAsync_CommandWritesLatin1_ReadsItWithTheChosenEncoding()
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), "Uses printf");
        var command = new ShellCommand { Command = "/usr/bin/printf", UseShell = false }
            .WithArgumentList("caf\\351")
            .WithOutputEncoding(Encoding.Latin1);

        var result = await _executor.ExecuteAsync(command, TestContext.Current.CancellationToken);

        result.StandardOutput.ShouldBe("café");
    }

    [Fact(DisplayName = "WriteInputAsync_NonAsciiText_ReachesTheCommandAsUtf8Bytes")]
    public async Task WriteInputAsync_NonAsciiText_ReachesTheCommandAsUtf8Bytes()
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), "Uses od");
        await using var process = await _executor.StartProcessAsync(
            new ShellCommand { Command = "/usr/bin/od", UseShell = false }.WithArgumentList("-An", "-tx1"),
            TestContext.Current.CancellationToken);
        var output = new StringBuilder();
        process.OutputReceived += line => output.Append(line);

        await process.WriteInputAsync("é", TestContext.Current.CancellationToken);
        process.StandardInput.Close();
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);

        output.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries).ShouldBe(["c3", "a9"]);
    }
}
