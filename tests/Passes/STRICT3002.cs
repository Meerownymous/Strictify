using System;
using System.Diagnostics;

namespace Passes.STRICT3002;

public sealed class Measured(Func<int> count)
{
    // The watch runs ahead of the count, and the time is read behind it.
    public (int Count, TimeSpan Time) Result()
    {
        var watch = Stopwatch.StartNew();
        return (count(), watch.Elapsed);
    }
}
