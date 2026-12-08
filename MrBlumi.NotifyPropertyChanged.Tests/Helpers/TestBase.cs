using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis;
using MrBlumi.NotifyPropertyChanged.Abstractions;
using Test.Generator.NotifyPropertyChanged;
using TUnit.Core.Exceptions;

namespace MrBlumi.NotifyPropertyChanged.Tests.Helpers;

public abstract class TestBase
{
    protected static Task Verify(params IEnumerable<string> source)
    {
        var sourceGenerator = new SourceCodeGenerator();
        var cancellationToken = TestContext.Current?.Execution.CancellationToken
            ?? throw new TUnitException("TestContext.Current is null. This should never happen.");

        var compilation = CSharpCompilation.Create(
            assemblyName: "Test",
            syntaxTrees: source
                .Select(x => CSharpSyntaxTree.ParseText(x, cancellationToken: cancellationToken))
                .ToArray(),
            references: [MetadataReference.CreateFromFile(typeof(NotifyOnChangeAttribute).Assembly.Location)]);

        var driver = CSharpGeneratorDriver
            .Create(sourceGenerator)
            .RunGenerators(compilation, cancellationToken);

        return Verifier.Verify(driver);
    }
}