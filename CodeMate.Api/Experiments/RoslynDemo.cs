using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CodeMate.Api.Experiments
{
    public class RoslynDemo
    {
        public void Analyze()
        {
            string sourceCode = """
        public class Calculator
        {
            public int Divide(int a, int b)
            {
                return a / b;
            }
        }
        """;

            // Step 1: Create Syntax Tree
            var syntaxTree = CSharpSyntaxTree.ParseText(sourceCode);

            // Step 2: Get Root Node
            var root = syntaxTree.GetRoot();

            // Step 3: Find Classes
            var classes = root.DescendantNodes()
                .OfType<ClassDeclarationSyntax>();

            foreach (var cls in classes)
            {
                Console.WriteLine($"Class: {cls.Identifier}");
            }

            // Step 4: Find Methods
            var methods = root.DescendantNodes()
                .OfType<MethodDeclarationSyntax>();

            foreach (var method in methods)
            {
                Console.WriteLine($"Method: {method.Identifier}");
            }

            // Step 5: Find Division Expressions
            var divisions = root.DescendantNodes()
                .OfType<BinaryExpressionSyntax>()
                .Where(x => x.IsKind(
                    SyntaxKind.DivideExpression));

            foreach (var division in divisions)
            {
                Console.WriteLine($"Division: {division}");
            }
        }
    }
}
