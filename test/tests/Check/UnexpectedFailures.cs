using Specht.Evaluation;
using Specht.Manifest;

namespace Specht.Tests.Check;

/// <summary>Failures no claim gives a code, each as the check that causes it; the null one leaves the check unregistered.</summary>
public sealed class UnexpectedFailures : TheoryData<Func<string, SchemaSourceSelection?, SpechtReport>?>
{
    public UnexpectedFailures()
    {
        Add(static (_, _) => throw new InvalidOperationException("The check broke on [brackets]."));
        Add(static (_, _) => throw new InvalidOperationException("The check broke.", new FormatException("The cause.")));
        Add(static (_, _) => throw new OperationCanceledException("The check was cancelled."));
        Add((Func<string, SchemaSourceSelection?, SpechtReport>?) null);
    }
}
