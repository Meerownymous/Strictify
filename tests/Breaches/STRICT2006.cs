using System.Collections.Generic;
using System.Linq;

namespace Breaches.STRICT2006;

public sealed class Report(IEnumerable<string> authors)
{
    public int Count() =>
        authors.Where(
            author => author.Length > 0
        )
            .Count();
}
