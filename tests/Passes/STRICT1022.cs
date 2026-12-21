namespace Passes.STRICT1022;

public sealed record StalePlan(int Age);

public sealed record FreshPlan(int Age);

// The OneOf of the package names every case in its type.
public sealed class Plans
{
    public bool IsStale(OneOf.OneOf<StalePlan, FreshPlan> outcome) => outcome is { Value: StalePlan };

    public string Named(OneOf.OneOf<StalePlan, FreshPlan> outcome) =>
        outcome.Value switch
        {
            StalePlan stale => $"stale for {stale.Age}",
            _ => "fresh"
        };
}
