namespace Passes.STRICT1016;

public sealed class Variable
{
    // System.Environment answers null for a variable that nobody set.
#pragma warning disable STRICT1016
    public bool IsSet(string name) => System.Environment.GetEnvironmentVariable(name) != null;
#pragma warning restore STRICT1016
}
