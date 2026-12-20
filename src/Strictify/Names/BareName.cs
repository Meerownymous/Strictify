using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;

namespace Strictify.Names;

/// <summary>The name, an interface's without its leading I.</summary>
public sealed class BareName(ITypeSymbol symbol) : IScalar<string>
{
    public string Value() =>
        symbol.TypeKind == TypeKind.Interface && Regex.IsMatch(symbol.Name, @"^I\p{Lu}")
            ? symbol.Name.Substring(1)
            : symbol.Name;
}
