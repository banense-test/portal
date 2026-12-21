using System.Diagnostics;
using System.Text.Json;
using Xunit;

namespace Portal.Tests.Script;

/// <summary>
/// The script-harness test area (Software Architecture Document, Implementation View —
/// "Script harness — executes the page script (AC-005)"): CLS-011 ClockingPressScript
/// (src/Portal.Web/wwwroot/js/clocking-retry.js) is EXECUTED by Node against a staged
/// clocking page — a stub DOM, a stub localStorage, a stub fetch and a virtual clock — and
/// its behaviour is asserted. A scenario that regresses fails here; nothing is asserted by
/// reading the script's source text (Implementation Model#F9, AC-005, R006).
/// </summary>
public class ClockingRetryScriptHarnessTests
{
    private static readonly Lazy<HarnessRun> Harness = new(HarnessRun.Execute);

    [Fact]
    public void The_press_is_held_in_localStorage_and_confirmed_with_the_Madrid_time()
        => AssertScenarioPassed("a press is held in localStorage and confirmed with the Madrid time");

    [Fact]
    public void An_offline_press_is_retried_with_the_same_key_and_the_same_press_timestamp()
        => AssertScenarioPassed("an offline press is retried with the same key and the same press timestamp");

    [Fact]
    public void The_retry_window_expires_to_the_report_it_to_HR_message()
        => AssertScenarioPassed("the retry window expires to the report it to HR message");

    [Fact]
    public void A_pending_press_restored_on_the_next_page_load_is_delivered()
        => AssertScenarioPassed("a pending press restored on the next page load is delivered with the same key and timestamp");

    [Fact]
    public void A_permanent_4xx_refusal_is_not_retried_and_clears_the_pending_press()
        => AssertScenarioPassed("a permanent 4xx refusal is not retried and clears the pending press");

    [Fact]
    public void A_5xx_answer_is_retried_within_the_same_window()
        => AssertScenarioPassed("a 5xx answer is retried like a network failure");

    private static void AssertScenarioPassed(string scenarioName)
    {
        var run = Harness.Value;
        var scenario = run.Scenarios.FirstOrDefault(entry => entry.Name == scenarioName);

        Assert.True(
            scenario is not null,
            $"The script harness did not report the scenario '{scenarioName}'.{Environment.NewLine}{run.FailureText}");

        Assert.True(
            scenario!.Passed,
            $"The script scenario '{scenarioName}' failed.{Environment.NewLine}{scenario.Error}{Environment.NewLine}{run.FailureText}");
    }

    private sealed record ScenarioResult(string Name, bool Passed, string? Error);

    private sealed record HarnessRun(int ExitCode, IReadOnlyList<ScenarioResult> Scenarios, string FailureText)
    {
        public static HarnessRun Execute()
        {
            var root = FindRepoRoot();
            var harnessPath = Path.Combine(root, "tests", "scripts", "clocking-retry.harness.mjs");
            var start = new ProcessStartInfo("node", $"\"{harnessPath}\"")
            {
                WorkingDirectory = root,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };

            try
            {
                using var process = Process.Start(start)
                    ?? throw new InvalidOperationException("node could not be started.");
                var errorTask = process.StandardError.ReadToEndAsync();
                var stdout = process.StandardOutput.ReadToEnd();
                var stderr = errorTask.GetAwaiter().GetResult();
                process.WaitForExit();

                var failureText = $"node exit {process.ExitCode}{Environment.NewLine}stdout:{Environment.NewLine}{stdout}{Environment.NewLine}stderr:{Environment.NewLine}{stderr}";

                return new HarnessRun(process.ExitCode, Parse(stdout), failureText);
            }
            catch (Exception exception)
            {
                return new HarnessRun(-1, Array.Empty<ScenarioResult>(), $"The script harness could not run: {exception.Message}");
            }
        }

        private static IReadOnlyList<ScenarioResult> Parse(string stdout)
        {
            try
            {
                using var document = JsonDocument.Parse(stdout);
                if (!document.RootElement.TryGetProperty("scenarios", out var array) || array.ValueKind != JsonValueKind.Array)
                {
                    return Array.Empty<ScenarioResult>();
                }

                var results = new List<ScenarioResult>();
                foreach (var entry in array.EnumerateArray())
                {
                    var name = entry.TryGetProperty("name", out var nameElement) ? nameElement.GetString() ?? string.Empty : string.Empty;
                    var passed = entry.TryGetProperty("passed", out var passedElement) && passedElement.GetBoolean();
                    var error = entry.TryGetProperty("error", out var errorElement) && errorElement.ValueKind == JsonValueKind.String
                        ? errorElement.GetString()
                        : null;

                    results.Add(new ScenarioResult(name, passed, error));
                }

                return results;
            }
            catch (JsonException)
            {
                return Array.Empty<ScenarioResult>();
            }
        }

        private static string FindRepoRoot()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Portal.sln")))
            {
                directory = directory.Parent;
            }

            return directory?.FullName
                ?? throw new InvalidOperationException("The repository root (Portal.sln) was not found above the test output directory.");
        }
    }
}
