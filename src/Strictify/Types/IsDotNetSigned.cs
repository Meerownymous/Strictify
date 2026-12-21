using System.Linq;
using Microsoft.CodeAnalysis;

namespace Strictify.Types;

/// <summary>Whether the assembly is signed with a key of the .NET runtime and its libraries.</summary>
public sealed class IsDotNetSigned(IAssemblySymbol assembly) : FactEnvelope(() =>
    // A project of the code has none of these keys, whatever its namespaces.
    string.Concat(
        assembly.Identity.PublicKeyToken
            .Select(part => part.ToString("x2"))
    ) is CORE_LIBRARY_TOKEN or RUNTIME_LIBRARIES_TOKEN or OPEN_LIBRARIES_TOKEN or FRAMEWORK_LIBRARIES_TOKEN
)
{
    // System.Private.CoreLib, which holds Object and Stream.
    private const string CORE_LIBRARY_TOKEN = "7cec85d7bea7798e";

    // Most libraries of the runtime, such as System.Runtime and System.Linq.Expressions.
    private const string RUNTIME_LIBRARIES_TOKEN = "b03f5f7f11d50a3a";

    // netstandard and the libraries that ship as packages too, such as System.Text.Json.
    private const string OPEN_LIBRARIES_TOKEN = "cc7b13ffcd2ddd51";

    // mscorlib, System and System.Core, which .NET Framework began with.
    private const string FRAMEWORK_LIBRARIES_TOKEN = "b77a5c561934e089";
}
