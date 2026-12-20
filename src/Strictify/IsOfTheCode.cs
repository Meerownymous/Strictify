using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify;

/// <summary>Whether the assembly is a project of the code: a package and the SDK deliver every other one.</summary>
public sealed class IsOfTheCode(IAssemblySymbol assembly, Compilation compilation, AnalyzerOptions options) : IFact
{
    public bool Holds() =>
        SymbolEqualityComparer.Default.Equals(assembly, compilation.Assembly) ||
        // Strictify.targets names the projects that this one references.
        new ListedNames(
            options.AnalyzerConfigOptionsProvider.GlobalOptions,
            "build_property.StrictifyProjects"
        ).Contains(assembly.Name);
}
