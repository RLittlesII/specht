namespace Specht.TestEvidence.Mtp.Tests;

internal sealed class SelectionOptionRows : TheoryData<string, string[]>
{
    public SelectionOptionRows()
    {
        Add("treenode-filter", ["/*/*/*/Case"]);
        Add("filter-uid", ["App.Tests.Case"]);
        Add("filter", ["FullyQualifiedName~Case"]);
        Add("filter-query", ["/App/App/Tests/Case"]);
        Add("filter-class", ["App.Tests"]);
        Add("filter-not-class", ["App.Tests"]);
        Add("filter-display-name", ["Case"]);
        Add("filter-not-display-name", ["Case"]);
        Add("filter-method", ["App.Tests.Case"]);
        Add("filter-not-method", ["App.Tests.Case"]);
        Add("filter-namespace", ["App"]);
        Add("filter-not-namespace", ["App"]);
        Add("filter-trait", ["Tier=Unit"]);
        Add("filter-not-trait", ["Tier=Unit"]);
        Add("explicit", ["only"]);
        Add("explicit", ["Only"]);
        Add("server", ["jsonrpc"]);
        Add("server", []);
    }
}
