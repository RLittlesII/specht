using System.Text.Json.Nodes;
using AwesomeAssertions;
using Specht.Analysis.Policy;

namespace Specht.Analysis.Tests.Policy;

[Trait("Tier", "Unit")]
public sealed class SchemaInputKindsUnitTests
{
    [Fact]
    public void AManifestNamedSchemaWithNoInputKind_WhenRead_ShouldBeTheSchemaFeatureRecordsAreValidatedAgainst()
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        inputs.RemoveAll(static input => input.Kind == "schema:feature");
        var configuration = JsonNode.Parse(inputs[0].Text!)!;
        configuration["frontmatterSchemas"] = JsonNode.Parse("""{"feature":"capability.schema.json"}""");
        inputs[0] = inputs[0] with { Text = configuration.ToJsonString() };
        var accepting = inputs.Append(new AnalysisInputFixture().WithKind("schema")
            .WithRelativePath(".specht/schema/frontmatter/capability.schema.json").WithText("{}")).ToArray();
        var rejecting = inputs.Append(new AnalysisInputFixture().WithKind("schema")
            .WithRelativePath(".specht/schema/frontmatter/capability.schema.json").WithText("""{"not":{}}""")).ToArray();

        // When
        var accepted = new AnalysisInputReader().Read(accepting, TestContext.Current.CancellationToken);
        var rejected = new AnalysisInputReader().Read(rejecting, TestContext.Current.CancellationToken);

        // Then
        accepted.Failures.Should().BeEmpty();
        accepted.Available.Should().BeTrue();
        rejected.Failures.Should().ContainSingle().Which.RelativePath.Should().Be("src/read/.spec/README.md");
    }

    [Fact]
    public void AFileTheManifestNamesForTwoKinds_WhenRead_ShouldBeTheSchemaForEachKind()
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        inputs.RemoveAll(static input => input.Kind is "schema:feature" or "schema:adr");
        var configuration = JsonNode.Parse(inputs[0].Text!)!;
        configuration["frontmatterSchemas"] = JsonNode.Parse("""{"feature":"records.schema.json","adr":"records.schema.json"}""");
        inputs[0] = inputs[0] with { Text = configuration.ToJsonString() };
        inputs.Add(new AnalysisInputFixture().WithKind("schema").WithRelativePath(".specht/schema/frontmatter/records.schema.json")
            .WithText("""{"type":"object"}"""));

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Available.Should().BeFalse();
        snapshot.Failures.Should().ContainSingle().Which.RelativePath.Should().Be(".spec/adr/0012.md");
    }

    [Fact]
    public void AnExplicitInputKind_WhenTheManifestNamesAnotherFileForTheKind_ShouldWinOverTheManifest()
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        var configuration = JsonNode.Parse(inputs[0].Text!)!;
        configuration["frontmatterSchemas"] = JsonNode.Parse("""{"feature":"capability.schema.json"}""");
        inputs[0] = inputs[0] with { Text = configuration.ToJsonString() };
        inputs.Add(new AnalysisInputFixture().WithKind("schema").WithRelativePath(".specht/schema/frontmatter/capability.schema.json")
            .WithText("""{"not":{}}"""));

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Failures.Should().BeEmpty();
        snapshot.Available.Should().BeTrue();
    }

    [Fact]
    public void TheManifestNamedFileExplicitlyGivenItsKind_WhenRead_ShouldBeTheKindsSchemaAndNotADuplicate()
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        inputs.RemoveAll(static input => input.Kind == "schema:feature");
        var configuration = JsonNode.Parse(inputs[0].Text!)!;
        configuration["frontmatterSchemas"] = JsonNode.Parse("""{"feature":"capability.schema.json"}""");
        inputs[0] = inputs[0] with { Text = configuration.ToJsonString() };
        inputs.Add(new AnalysisInputFixture().WithKind("schema:feature")
            .WithRelativePath(".specht/schema/frontmatter/capability.schema.json").WithText("{}"));

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Failures.Should().BeEmpty();
        snapshot.Available.Should().BeTrue();
    }

    [Fact]
    public void TwoInputsExplicitlyGivenOneKind_WhenRead_ShouldFailAsADuplicatedInput()
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        inputs.Add(new AnalysisInputFixture().WithKind("schema:feature").WithRelativePath("contracts/other-feature.json").WithText("{}"));

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Available.Should().BeFalse();
        snapshot.Failures.Should().ContainSingle();
    }

    [Fact]
    public void ADefaultNamedSchemaBesideTheFileTheManifestNames_WhenRead_ShouldNeitherBeTheKindsSchemaNorADuplicate()
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        inputs.RemoveAll(static input => input.Kind == "schema:feature");
        var configuration = JsonNode.Parse(inputs[0].Text!)!;
        configuration["frontmatterSchemas"] = JsonNode.Parse("""{"feature":"capability.schema.json"}""");
        inputs[0] = inputs[0] with { Text = configuration.ToJsonString() };
        inputs.Add(new AnalysisInputFixture().WithKind("schema").WithRelativePath(".specht/schema/frontmatter/capability.schema.json")
            .WithText("{}"));
        inputs.Add(new AnalysisInputFixture().WithKind("schema").WithRelativePath(".specht/schema/frontmatter/feature.schema.json")
            .WithText("""{"not":{}}"""));

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Failures.Should().BeEmpty();
        snapshot.Available.Should().BeTrue();
    }

    [Theory]
    [ClassData(typeof(FileNamedSchemas))]
    public void ASchemaNoManifestEntryNames_WhenRead_ShouldTakeTheKindItsFileNameGives(string path, string kind)
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        inputs.RemoveAll(input => input.Kind == "schema:" + kind);
        var accepting = inputs.Append(new AnalysisInputFixture().WithKind("schema").WithRelativePath(path).WithText("{}")).ToArray();
        var rejecting = inputs.Append(new AnalysisInputFixture().WithKind("schema").WithRelativePath(path).WithText("""{"not":{}}"""))
            .ToArray();

        // When
        var accepted = new AnalysisInputReader().Read(accepting, TestContext.Current.CancellationToken);
        var rejected = new AnalysisInputReader().Read(rejecting, TestContext.Current.CancellationToken);

        // Then
        accepted.Failures.Should().BeEmpty();
        accepted.Available.Should().BeTrue();
        rejected.Available.Should().BeFalse();
        rejected.Failures.Should().ContainSingle();
    }

    [Theory]
    [ClassData(typeof(AnalysedSchemaKinds))]
    public void AManifestNamedSchemaOfAnAnalysedKindThatIsNotDelivered_WhenRead_ShouldFailWithoutUsingTheDefaultNamedFile(string kind)
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        inputs.RemoveAll(input => input.Kind == "schema:" + kind);
        var configuration = JsonNode.Parse(inputs[0].Text!)!;
        configuration["frontmatterSchemas"] = new JsonObject { [kind] = "renamed.schema.json" };
        inputs[0] = inputs[0] with { Text = configuration.ToJsonString() };
        inputs.Add(new AnalysisInputFixture().WithKind("schema").WithRelativePath($".specht/schema/frontmatter/{kind}.schema.json")
            .WithText("{}"));

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Available.Should().BeFalse();
        snapshot.Catalog.Should().BeNull();
        snapshot.Failures.Should().ContainSingle().Which.RelativePath.Should().Be("config/consumer.json");
    }

    [Theory]
    [ClassData(typeof(UnreadSchemaKinds))]
    public void AManifestNamedSchemaOfAKindTheAnalysisNeverReadsThatIsNotDelivered_WhenRead_ShouldNotFail(string kind)
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        var configuration = JsonNode.Parse(inputs[0].Text!)!;
        configuration["frontmatterSchemas"] = new JsonObject { [kind] = "renamed.schema.json" };
        inputs[0] = inputs[0] with { Text = configuration.ToJsonString() };

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Failures.Should().BeEmpty();
        snapshot.Available.Should().BeTrue();
    }

    [Fact]
    public void AManifestNamedSchemaThatIsNotDelivered_WhenAnExplicitInputSuppliesItsKind_ShouldNotFail()
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        var configuration = JsonNode.Parse(inputs[0].Text!)!;
        configuration["frontmatterSchemas"] = JsonNode.Parse("""{"feature":"renamed.schema.json"}""");
        inputs[0] = inputs[0] with { Text = configuration.ToJsonString() };

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Failures.Should().BeEmpty();
        snapshot.Available.Should().BeTrue();
    }

    [Theory]
    [ClassData(typeof(UnusableNamedSchemas))]
    public void AFrontmatterSchemasValueThatIsNotAFileName_WhenRead_ShouldFailAtTheConfiguration(string value)
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        var configuration = JsonNode.Parse(inputs[0].Text!)!;
        configuration["frontmatterSchemas"] = new JsonObject { ["feature"] = JsonNode.Parse(value) };
        inputs[0] = inputs[0] with { Text = configuration.ToJsonString() };

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Available.Should().BeFalse();
        snapshot.Catalog.Should().BeNull();
        snapshot.Failures.Should().ContainSingle().Which.RelativePath.Should().Be("config/consumer.json");
    }
}
