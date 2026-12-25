using System.Text;
using Mythetech.Framework.Desktop.Secrets;
using Mythetech.Framework.Infrastructure.Secrets;
using Shouldly;

namespace Mythetech.Framework.Test.Infrastructure.Secrets;

/// <summary>
/// Runs the Linux calls against stand-in executables, so no test ever reaches a real keychain or secret service.
/// </summary>
public class NativeSecretManagerTests
{
    private const string Service = "mythetech/tests";

    private static string EchoArgsPath => Path.Combine(AppContext.BaseDirectory, "Mythetech.Framework.Test.EchoArgs");

    [Theory(DisplayName = "Linux: a name reaches secret-tool as one argument")]
    [InlineData("my api key")]
    [InlineData("token service other key x")]
    [InlineData("say \"hi\"")]
    public async Task GetSecret_NameWithSpacesOrQuotes_IsOneArgument(string key)
    {
        SkipOnWindows();

        var result = await Manager(EchoArgsPath).GetSecretLinuxCliAsync(key, TestContext.Current.CancellationToken);

        DecodeArgs(result.Value.ShouldNotBeNull().Value).ShouldBe(["lookup", "service", Service, "key", key]);
    }

    [Fact(DisplayName = "Linux: a secret that isn't there is not found")]
    public async Task GetSecret_ToolExitsWithoutAnError_IsNotFound()
    {
        SkipOnWindows();

        var result = await Manager("/usr/bin/false").GetSecretLinuxCliAsync("key", TestContext.Current.CancellationToken);

        result.ErrorKind.ShouldBe(SecretOperationErrorKind.NotFound);
    }

    // cat fails with a message, since none of the arguments is a file.
    [Fact(DisplayName = "Linux: an error from secret-tool is not reported as a missing secret")]
    public async Task GetSecret_ToolReportsAnError_IsNotNotFound()
    {
        SkipOnWindows();

        var result = await Manager("/bin/cat").GetSecretLinuxCliAsync("key", TestContext.Current.CancellationToken);

        result.ErrorKind.ShouldBe(SecretOperationErrorKind.Unknown);
    }

    [Theory(DisplayName = "Linux: the connection test passes when a lookup can be answered")]
    [InlineData("/usr/bin/false", true)]
    [InlineData("/usr/bin/true", true)]
    [InlineData("/bin/cat", false)]
    [InlineData("/no/such/secret-tool", false)]
    public async Task TestConnection_FollowsTheLookup(string tool, bool succeeds)
    {
        SkipOnWindows();

        var result = await Manager(tool).TestConnectionLinuxCliAsync(TestContext.Current.CancellationToken);

        result.Success.ShouldBe(succeeds);
        result.ErrorKind.ShouldBe(succeeds ? null : SecretOperationErrorKind.ConnectionFailed);
    }

    [Theory(DisplayName = "Windows: a secret Credential Manager can't hold is refused with the reason")]
    [InlineData(1280, true)]
    [InlineData(1281, false)]
    public void CheckWindowsLength_RefusesWhatDoesNotFit(int length, bool fits)
    {
        var refusal = NativeSecretManager.CheckWindowsLength(new string('x', length));

        if (fits)
        {
            refusal.ShouldBeNull();
        }
        else
        {
            refusal.ShouldNotBeNull().ErrorMessage.ShouldNotBeNull().ShouldContain("1280");
            refusal.ErrorKind.ShouldBe(SecretOperationErrorKind.Unknown);
        }
    }

    private static NativeSecretManager Manager(string tool) => new(Service) { SecretTool = tool };

    private static void SkipOnWindows() =>
        Assert.SkipWhen(OperatingSystem.IsWindows(), "Stands in for a Linux tool with Unix ones");

    private static List<string> DecodeArgs(string output) =>
        output.Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => Encoding.UTF8.GetString(Convert.FromBase64String(line["arg:".Length..])))
            .ToList();
}
