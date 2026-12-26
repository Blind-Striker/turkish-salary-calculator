using Turkish.HRSolutions.Tools.Tests.RepositoryGates.Support;

namespace Turkish.HRSolutions.Tools.Tests.RepositoryGates;

/// <summary>
/// An XTests.cs in Tools.Tests or in the library's tests whose subject has exactly one Internal-dropped source folder in the
/// paired tools or library project, and whose own folder differs from that folder. The library's tests mirror it below Unit/.
/// </summary>
internal static class MirrorGuard
{
    public const string Rule = "Mirror";
    public const string Text = "An XTests.cs whose unique subject folder in the paired project, with Internal segments dropped, differs from its own folder.";

    public static IReadOnlyList<RepositoryGateSite> Find(TestSourceCorpus corpus)
    {
        var sites = new List<RepositoryGateSite>();
        (string Tests, string Source, string Below)[] pairs =
        [
            ("tests/Turkish.HRSolutions.Tools.Tests/", "tools/Turkish.HRSolutions.Tools/", string.Empty),
            ("tests/Turkish.HRSolutions.SalaryCalculator.Tests/", "src/Turkish.HRSolutions.SalaryCalculator/", "Unit"),
        ];
        foreach (var (tests, source, below) in pairs)
        {
            var subjects = corpus.Paths.Where(path => path.StartsWith(source, StringComparison.Ordinal) && path.EndsWith(".cs", StringComparison.Ordinal))
                .Select(path => path[source.Length..])
                .GroupBy(static path => path[(path.LastIndexOf('/', StringComparison.Ordinal) + 1)..].Split('.')[0], StringComparer.Ordinal)
                .ToDictionary(static group => group.Key,
                    static group => group.Select(static path => string.Join('/', Folder(path).Split('/').Where(static part => part != "Internal")))
                        .Distinct(StringComparer.Ordinal).ToArray(), StringComparer.Ordinal);
            foreach (var path in corpus.Paths.Where(path => path.StartsWith(tests, StringComparison.Ordinal) && path.EndsWith("Tests.cs", StringComparison.Ordinal)))
            {
                var relative = path[tests.Length..];
                var subject = relative[(relative.LastIndexOf('/', StringComparison.Ordinal) + 1)..^"Tests.cs".Length];
                if (!subjects.TryGetValue(subject, out var homes) || homes.Length != 1)
                {
                    continue;
                }

                var expected = string.Join('/', new[] { below, homes[0] }.Where(static part => part.Length > 0));
                if (!string.Equals(expected, Folder(relative), StringComparison.Ordinal))
                {
                    sites.Add(new RepositoryGateSite(path, 1, 0, Rule, $"{Text} Expected folder '{expected}'."));
                }
            }
        }

        return sites;
    }

    private static string Folder(string relative)
    {
        var slash = relative.LastIndexOf('/', StringComparison.Ordinal);
        return slash < 0 ? string.Empty : relative[..slash];
    }
}
