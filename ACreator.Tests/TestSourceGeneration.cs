using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace ACreator.Tests;

public class TestSourceGeneration
{
    [Fact]
    public Task Test_class_with_primary_ctor() => VerifyGeneration(
        """
        [ACreator.GenerateCreateMethod]
        public partial class Person(string firstName, string lastName)
        {
            public string FirstName { get; } = firstName;
            public string LastName { get; } = lastName;
        }
        """);

    [Fact]
    public Task Test_class_with_old_school_ctor() => VerifyGeneration(
        """
        [ACreator.GenerateCreateMethod]
        public partial class Person
        {
            public Person(string firstName, string lastName)
            {
                FirstName = firstName;
                LastName = lastName;
            }
            public string FirstName { get; };
            public string LastName { get; };
        }
        """);

    [Fact]
    public Task Test_record() => VerifyGeneration(
        """
        [ACreator.GenerateCreateMethod]
        public partial record Person(string FirstName, string FirstName);
        """);

    [Fact]
    public Task Test_record_customName() => VerifyGeneration(
        """
        [ACreator.GenerateCreateMethod("BetterCreate")]
        public partial record Person(string FirstName, string FirstName);
        """);

    [Fact]
    public Task Test_record_customName_2() => VerifyGeneration(
        """
        [ACreator.GenerateCreateMethod(methodName: "BetterCreate")]
        public partial record Person(string FirstName, string FirstName);
        """);

    private static async Task VerifyGeneration(string source)
    {
        SyntaxTree syntaxTree = CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.Current.CancellationToken);

        // Create a Roslyn compilation for the syntax tree.
        CSharpCompilation compilation = CSharpCompilation.Create(assemblyName: "Tests", syntaxTrees: [syntaxTree]);

        // Create an instance of our EnumGenerator incremental source generator
        var generator = new CreateMethodGenerator();

        // The GeneratorDriver is used to run our generator against a compilation
        var driver = CSharpGeneratorDriver
            .Create(generator)
            .RunGenerators(compilation, TestContext.Current.CancellationToken);

        await Verify(driver);
    }
}
