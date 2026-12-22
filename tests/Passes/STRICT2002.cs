using System.Collections.Generic;
using System.Linq;

namespace Passes.STRICT2002;

public sealed class Report(IEnumerable<string> authors)
{
  public int Count() =>
    authors.Distinct()
      .Count();
}
