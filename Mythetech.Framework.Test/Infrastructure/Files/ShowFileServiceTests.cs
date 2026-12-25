using Mythetech.Framework.Desktop.Services;
using Shouldly;

namespace Mythetech.Framework.Test.Infrastructure.Files;

public class ShowFileServiceTests : IDisposable
{
    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory("show-file-");

    [Theory(DisplayName = "macOS opens a plain folder, whatever its name holds")]
    [InlineData("plain")]
    [InlineData("My.Project")]
    [InlineData("say \"hi\" -a Calculator")]
    public void PlainFolder_IsOpened(string name)
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), "Windows refuses quotes in a name");
        var folder = _root.CreateSubdirectory(name).FullName;

        ShowFileService.MacOpenFolder(folder).ArgumentList.ShouldBe([folder]);
    }

    [Theory(DisplayName = "macOS reveals an app bundle instead of starting it")]
    [InlineData("Tool.app")]
    [InlineData("Tool.APP")]
    [InlineData("Tool.app/")]
    public void AppBundle_IsRevealed(string name)
    {
        _root.CreateSubdirectory(name);
        var folder = Path.Combine(_root.FullName, name);

        ShowFileService.MacOpenFolder(folder).ArgumentList.ShouldBe(["-R", folder]);
    }

    [Theory(DisplayName = "macOS reveals a link that leads to an app bundle")]
    [InlineData("")]
    [InlineData("/")]
    public void LinkToAppBundle_IsRevealed(string ending)
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), "Creating a link needs extra rights on Windows");
        var bundle = _root.CreateSubdirectory("Tool.app").FullName;
        var inner = Path.Combine(_root.FullName, "inner");
        var outer = Path.Combine(_root.FullName, "docs");
        Directory.CreateSymbolicLink(inner, bundle);
        Directory.CreateSymbolicLink(outer, inner);

        ShowFileService.MacOpenFolder(outer + ending).ArgumentList.ShouldBe(["-R", outer + ending]);
    }

    public void Dispose() => _root.Delete(recursive: true);
}
