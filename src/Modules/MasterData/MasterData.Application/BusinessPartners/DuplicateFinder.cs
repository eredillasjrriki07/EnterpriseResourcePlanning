using MasterData.Application.Abstractions;
using MasterData.Domain.BusinessPartners;
using MasterData.Domain.Common;

namespace MasterData.Application.BusinessPartners;

// Suggests partners that may be the same party. It only warns: a similar name never blocks by itself.
public sealed class DuplicateFinder(IBusinessPartnerQueries queries)
{
    private const int MaxMatches = 10;
    private const double SimilarNameThreshold = 0.85;

    private static readonly HashSet<string> CompanySuffixes =
        ["INC", "INCORPORATED", "LTD", "LIMITED", "CORP", "CORPORATION", "CO", "COMPANY", "LLC", "PLC", "GMBH", "SA", "THE"];

    // Takes a built partner, because its contact values and identifiers are already normalized
    public async Task<IReadOnlyList<DuplicateMatch>> FindAsync(BusinessPartner partner, CancellationToken ct)
    {
        var probe = new DuplicateProbe(
            Words(partner.LegalName).Concat(Words(partner.DisplayName)).Distinct().ToList(),
            partner.ContactPoints.Where(c => c.Type != ContactPointType.Website).Select(c => c.Value).Distinct().ToList(),
            partner.Identifiers.Select(i => i.NormalizedValue).Distinct().ToList()
        );

        var candidates = await queries.FindPossibleDuplicatesAsync(probe, ct);

        return candidates
            .Where(candidate => candidate.Id != partner.Id)
            .Select(candidate => Score(partner, probe, candidate))
            .Where(match => match.MatchedOn.Count > 0)
            .OrderByDescending(match => match.Score)
            .ThenBy(match => match.PartnerCode, StringComparer.Ordinal)
            .Take(MaxMatches)
            .ToList();
    }

    private static DuplicateMatch Score(BusinessPartner partner, DuplicateProbe probe, DuplicateSource candidate)
    {
        var score = 0;
        var matchedOn = new List<string>();

        if (probe.IdentifierValues.Intersect(candidate.IdentifierValues).Any())
            Match("identifier", 100);

        var similarity = NameSimilarity(partner, candidate);
        if (similarity >= 1) Match("name", 90);
        else if (similarity >= SimilarNameThreshold) Match("similarName", 70);

        if (probe.ContactValues.Intersect(candidate.ContactValues).Any())
            Match("contact", 60);

        return new DuplicateMatch(candidate.Id, candidate.PartnerCode, candidate.DisplayName, score, matchedOn);

        void Match(string field, int points)
        {
            matchedOn.Add(field);
            score = Math.Max(score, points);
        }
    }

    private static double NameSimilarity(BusinessPartner partner, DuplicateSource candidate)
    {
        string[] ours = [NameKey(partner.LegalName), NameKey(partner.DisplayName)];
        string[] theirs = [NameKey(candidate.LegalName), NameKey(candidate.DisplayName)];

        return ours.SelectMany(a => theirs.Select(b => Similarity(a, b))).Max();
    }

    private static string NameKey(string name) => string.Concat(Words(name));

    private static IReadOnlyList<string> Words(string name)
    {
        var cleaned = new string(name.Select(c => char.IsLetterOrDigit(c) ? char.ToUpperInvariant(c) : ' ').ToArray());
        var words = cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var meaningful = words.Where(word => !CompanySuffixes.Contains(word)).ToList();

        return meaningful.Count > 0 ? meaningful : words; // "The Company Inc" is still a name
    }

    // Dice coefficient on letter pairs: 1 = the same, 0 = nothing in common
    private static double Similarity(string a, string b)
    {
        if (a == b) return a.Length > 0 ? 1 : 0;
        if (a.Length < 2 || b.Length < 2) return 0;

        var remaining = Pairs(b).ToList();
        var total = a.Length - 1 + remaining.Count;
        var shared = Pairs(a).Count(remaining.Remove);

        return Math.Min(2.0 * shared / total, 0.99); // 1 is reserved for equal names

        static IEnumerable<string> Pairs(string s) => Enumerable.Range(0, s.Length - 1).Select(i => s.Substring(i, 2));
    }
}
