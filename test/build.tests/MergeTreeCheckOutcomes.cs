namespace Specht.Build.Tests;

public sealed class MergeTreeCheckOutcomes : TheoryData<int, bool>
{
    public MergeTreeCheckOutcomes()
    {
        Add(0, false);
        Add(1, false);
        Add(0, true);
    }
}
