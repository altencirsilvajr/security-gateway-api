using SecurityGateway.Domain;

namespace SecurityGateway.Tests;

public sealed class ArchitectureGovernanceTests
{
    [Fact]
    public void Domain_exposes_distinct_operational_and_administrative_scopes()
    {
        Assert.NotEqual(SecurityScopes.OperationsRead, SecurityScopes.AdministrationRead);
    }

    [Fact]
    public void Every_adr_is_cited_by_a_journal_entry()
    {
        var root = FindRepositoryRoot();
        var journals = string.Join('\n', Directory.GetFiles(Path.Combine(root, "journal"), "*.md").Select(File.ReadAllText));
        foreach (var adr in Directory.GetFiles(Path.Combine(root, "docs", "adr"), "ADR-*.md"))
            Assert.Contains(Path.GetFileNameWithoutExtension(adr).Split('-').Take(2).Aggregate((left, right) => $"{left}-{right}"), journals);
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "SecurityGateway.sln"))) directory = directory.Parent;
        return directory?.FullName ?? throw new DirectoryNotFoundException("Repository root was not found.");
    }
}
