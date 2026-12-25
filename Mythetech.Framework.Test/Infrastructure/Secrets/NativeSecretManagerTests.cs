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

    private static NativeSecretManager Manager(string tool) => new(Service) { SecretTool = tool };

    private static void SkipOnWindows() =>
        Assert.SkipWhen(OperatingSystem.IsWindows(), "Stands in for a Linux tool with Unix ones");

    private static List<string> DecodeArgs(string output) =>
        output.Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => Encoding.UTF8.GetString(Convert.FromBase64String(line["arg:".Length..])))
            .ToList();
}
