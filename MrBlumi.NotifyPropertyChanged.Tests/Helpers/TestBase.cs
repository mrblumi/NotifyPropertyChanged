using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis;
using MrBlumi.NotifyPropertyChanged.Abstractions;
using SnapshotAssertions;
using Test.Generator.NotifyPropertyChanged;
using TUnit.Core.Exceptions;

namespace MrBlumi.NotifyPropertyChanged.Tests.Helpers;

public abstract class TestBase
{
    private CancellationToken Token => TestContext.Current?.Execution.CancellationToken
        ?? throw new TUnitException("TestContext.Current is null. This should never happen.");

    private TestDetails Details => TestContext.Current!.Metadata.TestDetails
        ?? throw new TUnitException("TestContext.Current is null. This should never happen.");

    protected async Task Verify(params IEnumerable<string> source)
    {
        var sourceGenerator = new SourceCodeGenerator();

        var compilation = CSharpCompilation.Create(
            assemblyName: "Test",
            syntaxTrees: source
                .Select(x => CSharpSyntaxTree.ParseText(x, cancellationToken: Token))
                .ToArray(),
            references: [MetadataReference.CreateFromFile(typeof(NotifyOnChangeAttribute).Assembly.Location)]);

        var sources = CSharpGeneratorDriver
            .Create(sourceGenerator)
            .RunGenerators(compilation, Token)
            .GetRunResult().Results
            .SelectMany(x => x.GeneratedSources);

        using var _ = Assert.Multiple();
        foreach (var s in sources)
            await Assert
                .That($"//HintName: {s.HintName}\r\n{s.SourceText}")
                .MatchesSnapshotFile($"Snapshots/{Details.ClassType.Name}.{Details.MethodName}#{s.HintName}")
                .WithOptions(SnapshotOptions.Default with { LineEndingMode = SnapshotLineEndingMode.NormalizeToLF });
    }
}