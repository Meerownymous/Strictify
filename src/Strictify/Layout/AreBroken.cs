using System.Linq;

namespace Strictify.Layout;

/// <summary>Whether a "." of the chain begins a line.</summary>
public sealed class AreBroken(ChainLinks links) : IFact
{
    public bool Holds() => links.Any(link => link.Sign.BeginsLine());
}
