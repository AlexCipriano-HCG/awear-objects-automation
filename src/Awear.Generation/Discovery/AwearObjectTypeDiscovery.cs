using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Awear.Generation.Discovery;

/// <summary>
/// Finds every class that (directly or transitively) derives from AwearObj_CFG under
/// Packages/com.aweardev.hit/Editor/Session/Awear_Objects in a Unity project checkout.
///
/// Replaces the legacy regex-over-source-lines scan with a real Roslyn compilation query,
/// so multi-line declarations, generics, attributes between "class" and the name, and
/// partial classes split across files all resolve correctly.
/// </summary>
public static class AwearObjectTypeDiscovery
{
    private const string AwearObjCfgBaseTypeName = "AwearObj_CFG";
    private const string AwearObjectsRelativePath = "Packages/com.aweardev.hit/Editor/Session/Awear_Objects";

    public static IReadOnlySet<string> GetAllDerivedAwearObjCfgClassNames(string unityProjectPath)
    {
        var awearObjectsDir = Path.Combine(unityProjectPath, AwearObjectsRelativePath);
        var sourceFiles = Directory.EnumerateFiles(awearObjectsDir, "*.cs", SearchOption.AllDirectories);
        return GetAllDerivedAwearObjCfgClassNames(sourceFiles.Select(File.ReadAllText));
    }

    public static IReadOnlySet<string> GetAllDerivedAwearObjCfgClassNames(IEnumerable<string> sourceTexts)
    {
        var syntaxTrees = sourceTexts.Select(text => CSharpSyntaxTree.ParseText(text)).ToList();

        var compilation = CSharpCompilation.Create(
            assemblyName: "AwearObjectTypeDiscovery",
            syntaxTrees: syntaxTrees,
            references: [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)],
            options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        var result = new HashSet<string>(StringComparer.Ordinal) { AwearObjCfgBaseTypeName };

        foreach (var tree in syntaxTrees)
        {
            var model = compilation.GetSemanticModel(tree);
            var classDeclarations = tree.GetRoot().DescendantNodes().OfType<ClassDeclarationSyntax>();

            foreach (var classDeclaration in classDeclarations)
            {
                if (model.GetDeclaredSymbol(classDeclaration) is INamedTypeSymbol symbol &&
                    IsDerivedFromAwearObjCfg(symbol))
                {
                    result.Add(symbol.Name);
                }
            }
        }

        return result;
    }

    private static bool IsDerivedFromAwearObjCfg(INamedTypeSymbol symbol)
    {
        for (var baseType = symbol.BaseType; baseType is not null; baseType = baseType.BaseType)
        {
            if (baseType.Name == AwearObjCfgBaseTypeName)
            {
                return true;
            }
        }

        return false;
    }
}
