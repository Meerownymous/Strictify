using System.Collections.Generic;
using System.Linq;

namespace Breaches.STRICT2002;

public sealed class Report(IEnumerable<string> authors)
{
    public string Text() =>
        string.Join(
            ", ",
            authors.Distinct().Order()
                .Take(3)
        );
}
