using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace ACreator
{
    [Generator]
    public class CreateMethodGenerator : IIncrementalGenerator
    {
        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            context.RegisterPostInitializationOutput(static postInitializationContext =>
            {
                postInitializationContext.AddEmbeddedAttributeDefinition();
                postInitializationContext.AddSource("GenerateCreateMethodAttribute.cs", SourceText.From("""
                    using System;
                    using Microsoft.CodeAnalysis;
                    namespace ACreator
                    {
                        [AttributeUsage(AttributeTargets.Class), Embedded]
                        internal sealed class GenerateCreateMethodAttribute : Attribute
                        {
                            public GenerateCreateMethodAttribute(string methodName = "Create")
                            {
                            }
                        }
                    }
                    """, Encoding.UTF8));
                });

            var pipeline = context.SyntaxProvider.ForAttributeWithMetadataName(
                fullyQualifiedMetadataName: "ACreator.GenerateCreateMethodAttribute",
                predicate: static (syntaxNode, cancellationToken) => syntaxNode is ClassDeclarationSyntax or RecordDeclarationSyntax,
                transform: static (context, cancellationToken) => FindTypeInfo(context)
            );

            context.RegisterSourceOutput(pipeline, static (context, model) =>
            {
                if (model is { })
                {
                    context.AddSource($"{model.Namespace}.{model.TypeName}.g.cs", SourceText.From(
                        $$"""
                        namespace {{model.Namespace}};
                        public partial {{model.Type}} {{model.TypeName}}
                        {
                            public static {{model.TypeName}} {{model.MethodName}}({{GetParameters(model.ConstructorParameters)}})
                            {
                                return new {{model.TypeName}}({{GetParameterNames(model.ConstructorParameters)}});
                            }
                        }
                        """, Encoding.UTF8));
                }
            });
        }

        private static string GetParameters(ParameterListSyntax parameters) =>
            string.Join(", ", parameters.Parameters.Select(p => $"{p.Type} {CreateParameterName(p.Identifier.Text)}"));

        private static string GetParameterNames(ParameterListSyntax parameters) =>
            string.Join(", ", parameters.Parameters.Select(p => CreateParameterName(p.Identifier.Text)));

        private static string CreateParameterName(string name) => name switch
        {
            null => "unknown",
            { Length: 0 } => name,
            { Length: 1 } => name.ToLowerInvariant(),
            _ => char.ToLowerInvariant(name[0]) + name.Substring(1)
        };

        private static Model? FindTypeInfo(GeneratorAttributeSyntaxContext context)
        {
            var typeName = context.TargetSymbol.Name;
            var @namespace = context.TargetSymbol.ContainingNamespace?.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat.WithGlobalNamespaceStyle(SymbolDisplayGlobalNamespaceStyle.Omitted));
            var methodValue = context.TargetNode
                .DescendantNodes()
                .OfType<AttributeSyntax>()
                .Where(x => x.Name.NormalizeWhitespace().ToFullString() == "GenerateCreateMethod" || x.Name.NormalizeWhitespace().ToFullString() == "ACreator.GenerateCreateMethod")
                .FirstOrDefault()
                ?.ArgumentList
                ?.Arguments
                .FirstOrDefault()
                ?.DescendantNodes()
                .OfType<LiteralExpressionSyntax>()
                .FirstOrDefault()
                ?.Token.Value?.ToString();

            var methodName = SyntaxFacts.IsValidIdentifier(methodValue) ? methodValue : "Create";

            if (context.TargetNode is TypeDeclarationSyntax typeSyntax && @namespace is { })
            {
                var type = typeSyntax.Keyword.ValueText;

                if (typeSyntax.ParameterList is { })
                {
                    // Primary constructor syntax
                    return new Model(@namespace, type, typeName, methodName, typeSyntax.ParameterList);
                }
                else if (typeSyntax.DescendantNodes().OfType<ConstructorDeclarationSyntax>().FirstOrDefault() is { } ctor)
                {
                    // Old-school constructor syntax
                    return new Model(@namespace, type, typeName, methodName, ctor.ParameterList);
                }
            }

            return null;
        }

        private class Model(string @namespace, string type, string typeName, string methodName, ParameterListSyntax constructorParameters)
        {
            public string Namespace { get; } = @namespace;
            public string TypeName { get; } = typeName;
            public string MethodName { get; } = methodName;
            public string Type { get; } = type;
            public ParameterListSyntax ConstructorParameters { get; } = constructorParameters;
        }
    }
}