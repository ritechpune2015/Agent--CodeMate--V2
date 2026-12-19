using CodeMate.Api.Services;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.ComponentModel;
using System.Text.Json;

namespace CodeMate.Api.Models
{
    public class CodeAnalyzerTool
    {
        private readonly IWorkspaceFileService _fileService;
        private readonly ILogger<CodeAnalyzerTool> _logger;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true
        };

        public CodeAnalyzerTool(
            IWorkspaceFileService fileService,
            ILogger<CodeAnalyzerTool> logger)
        {
            _fileService = fileService;
            _logger = logger;
        }

        [Description(
            "Analyze an actual C# source file from the configured CodeMate workspace. " +
            "Use Roslyn to inspect classes, methods, properties, syntax errors, " +
            "and potential code-quality issues. This tool only reads files. " +
            "It never modifies or executes source code.")]
        public async Task<string> AnalyzeFile(
            [Description(
            "Relative path of the C# file inside the configured workspace. " +
            "Example: EmployeeManagement/EmployeeService.cs")]
        string relativeFilePath)
        {
            _logger.LogInformation(
                "Code analysis started for {FilePath}",
                relativeFilePath);

            try
            {
                // STEP 1: Read actual C# source file.
                string sourceCode =
                    await _fileService.ReadCSharpFileAsync(relativeFilePath);

                // STEP 2: Parse source code using Roslyn.
                var syntaxTree = CSharpSyntaxTree.ParseText(
                    sourceCode,
                    new CSharpParseOptions(LanguageVersion.Latest),
                    relativeFilePath);

                // STEP 3: Get root syntax node.
                var root = await syntaxTree.GetRootAsync();

                var result = new CodeAnalysisResult
                {
                    Success = true,
                    FileName = Path.GetFileName(relativeFilePath),
                    TotalLines = sourceCode.Split('\n').Length
                };

                // STEP 4: Analyze classes, records and structs.
                AnalyzeCodeStructure(root, result);

                // STEP 5: Analyze syntax diagnostics.
                AnalyzeSyntaxDiagnostics(syntaxTree, result);

                // STEP 6: Run custom code-quality checks.
                AnalyzeDivisionExpressions(root, result);

                AnalyzeFirstMethodCalls(root, result);

                AnalyzeTodoComments(root, result);

                result.Message =
                    "C# source analysis completed successfully.";

                _logger.LogInformation(
                    "Code analysis completed. Findings: {Count}",
                    result.Findings.Count);

                return JsonSerializer.Serialize(
                    result,
                    JsonOptions);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Code analysis failed for {FilePath}",
                    relativeFilePath);

                return JsonSerializer.Serialize(new
                {
                    success = false,
                    fileName = Path.GetFileName(relativeFilePath),
                    message = ex.Message
                }, JsonOptions);
            }
        }

        // --------------------------------------------------
        // 1. Analyze classes, methods and properties
        // --------------------------------------------------

        private static void AnalyzeCodeStructure(
            SyntaxNode root,
            CodeAnalysisResult result)
        {
            var declarations = root.DescendantNodes()
                .Where(node =>
                    node is ClassDeclarationSyntax ||
                    node is RecordDeclarationSyntax ||
                    node is StructDeclarationSyntax);

            foreach (var declaration in declarations)
            {
                var classInfo = new CodeStructureInfo
                {
                    Name = GetTypeName(declaration),
                    Kind = GetTypeKind(declaration),
                    LineNumber = GetLineNumber(declaration)
                };

                // Find methods belonging directly to this type.
                foreach (var method in declaration
                    .DescendantNodes()
                    .OfType<MethodDeclarationSyntax>()
                    .Where(m => m.Parent == declaration))
                {
                    var methodInfo = new MethodInfo
                    {
                        Name = method.Identifier.Text,
                        ReturnType = method.ReturnType.ToString(),
                        LineNumber = GetLineNumber(method)
                    };

                    foreach (var parameter in method.ParameterList.Parameters)
                    {
                        string parameterText =
                            $"{parameter.Type?.ToString() ?? "var"} " +
                            $"{parameter.Identifier.Text}";

                        methodInfo.Parameters.Add(parameterText);
                    }

                    classInfo.Methods.Add(methodInfo);
                }

                // Find properties belonging directly to this type.
                foreach (var property in declaration
                    .DescendantNodes()
                    .OfType<PropertyDeclarationSyntax>()
                    .Where(p => p.Parent == declaration))
                {
                    classInfo.Properties.Add(
                        $"{property.Type} {property.Identifier.Text}");
                }

                result.Classes.Add(classInfo);
            }
        }

        private static string GetTypeName(SyntaxNode declaration)
        {
            return declaration switch
            {
                ClassDeclarationSyntax c => c.Identifier.Text,
                RecordDeclarationSyntax r => r.Identifier.Text,
                StructDeclarationSyntax s => s.Identifier.Text,
                _ => "Unknown"
            };
        }

        private static string GetTypeKind(SyntaxNode declaration)
        {
            return declaration switch
            {
                ClassDeclarationSyntax => "Class",
                RecordDeclarationSyntax => "Record",
                StructDeclarationSyntax => "Struct",
                _ => "Unknown"
            };
        }

        // --------------------------------------------------
        // 2. Analyze Roslyn syntax diagnostics
        // --------------------------------------------------

        private static void AnalyzeSyntaxDiagnostics(
            SyntaxTree syntaxTree,
            CodeAnalysisResult result)
        {
            var diagnostics = syntaxTree.GetDiagnostics();

            foreach (var diagnostic in diagnostics)
            {
                var lineSpan = diagnostic.Location.GetLineSpan();

                result.Diagnostics.Add(new CodeDiagnosticInfo
                {
                    Id = diagnostic.Id,
                    Severity = diagnostic.Severity.ToString(),
                    Message = diagnostic.GetMessage(),
                    LineNumber = lineSpan.StartLinePosition.Line + 1
                });
            }
        }

        // --------------------------------------------------
        // 3. Detect division expressions
        // --------------------------------------------------

        private static void AnalyzeDivisionExpressions(
            SyntaxNode root,
            CodeAnalysisResult result)
        {
            var expressions = root.DescendantNodes()
                .OfType<BinaryExpressionSyntax>()
                .Where(expression =>
                    expression.IsKind(SyntaxKind.DivideExpression) ||
                    expression.IsKind(SyntaxKind.DivideAssignmentExpression));

            foreach (var expression in expressions)
            {
                result.Findings.Add(new CodeFinding
                {
                    RuleId = "CM001",
                    Severity = "Warning",
                    Category = "Potential Runtime Error",
                    Message =
                        $"Division expression detected: '{expression}'. " +
                        "Review whether the denominator can be zero " +
                        "and whether appropriate validation is required.",
                    LineNumber = GetLineNumber(expression)
                });
            }
        }

        // --------------------------------------------------
        // 4. Detect First() method calls
        // --------------------------------------------------

        private static void AnalyzeFirstMethodCalls(
            SyntaxNode root,
            CodeAnalysisResult result)
        {
            var invocations = root.DescendantNodes()
                .OfType<InvocationExpressionSyntax>();

            foreach (var invocation in invocations)
            {
                if (invocation.Expression is not MemberAccessExpressionSyntax memberAccess)
                {
                    continue;
                }

                if (memberAccess.Name.Identifier.Text != "First")
                {
                    continue;
                }

                result.Findings.Add(new CodeFinding
                {
                    RuleId = "CM002",
                    Severity = "Warning",
                    Category = "Collection Safety",
                    Message =
                        $"First() call detected: '{invocation}'. " +
                        "It can throw InvalidOperationException when " +
                        "the collection contains no matching elements. " +
                        "Review whether FirstOrDefault() or explicit " +
                        "validation is more appropriate.",
                    LineNumber = GetLineNumber(invocation)
                });
            }
        }

        // --------------------------------------------------
        // 5. Detect TODO comments
        // --------------------------------------------------

        private static void AnalyzeTodoComments(
            SyntaxNode root,
            CodeAnalysisResult result)
        {
            var comments = root.DescendantTrivia(
                    descendIntoTrivia: true)
                .Where(trivia =>
                    trivia.IsKind(SyntaxKind.SingleLineCommentTrivia) ||
                    trivia.IsKind(SyntaxKind.MultiLineCommentTrivia) ||
                    trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) ||
                    trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia));

            foreach (var comment in comments)
            {
                if (!comment.ToString().Contains(
                    "TODO",
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                result.Findings.Add(new CodeFinding
                {
                    RuleId = "CM003",
                    Severity = "Info",
                    Category = "Code Maintenance",
                    Message =
                        $"TODO comment detected: {comment}. " +
                        "Review whether the pending implementation is required.",
                    LineNumber = GetLineNumber(comment)
                });
            }
        }

        // --------------------------------------------------
        // Helper
        // --------------------------------------------------

        private static int GetLineNumber(SyntaxNode node)
        {
            return node.GetLocation()
                .GetLineSpan()
                .StartLinePosition.Line + 1;
        }

        private static int GetLineNumber(SyntaxTrivia trivia)
        {
            return trivia.GetLocation()
                .GetLineSpan()
                .StartLinePosition.Line + 1;
        }
    }

}

