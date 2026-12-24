using System.ComponentModel;
using DotnetTestRunnerMcp.Models;
using ModelContextProtocol.Server;

namespace DotnetTestRunnerMcp.Tools;

[McpServerToolType]
public sealed class RunAllTestsInClassesTool(RunTestsTool runTestsTool)
{
    [McpServerTool(UseStructuredContent = true)]
    [Description(
        "Run only the named test classes in one project. Pass class names directly, not methods or CLI filters. Returns a RunId for get_failure_details."
    )]
    public Task<RunTestsTool.Result> RunAllTestsInClasses(
        [Description("Path to the test project (.csproj).")] string projectPath,
        [Description("One or more class names. Short names match across namespaces; use qualified names to narrow the selection.")]
            string[] classNames,
        [Description("Optional working directory to resolve the project path.")] string? workingDirectory = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(classNames);
        // A null ClassName would select the whole project instead of failing validation.
        var selections = Array.ConvertAll(classNames, name =>
            new TestSelection(projectPath, ClassName: name ?? string.Empty));
        return runTestsTool.RunTests(
            selections,
            workingDirectory: workingDirectory,
            cancellationToken: cancellationToken
        );
    }
}
