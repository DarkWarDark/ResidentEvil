using ResidentEvil.Models;

namespace ResidentEvil.Data;

/// <summary>
/// Adds the starting "Related entries" links, matched by entry Name.
/// Names that do not exist in your database are skipped and printed to the console,
/// so adjust the strings below to match your entries exactly (check the Entries page).
/// Safe to run many times: only missing pairs are added.
/// </summary>
public static class RelationSeeder
{
    private static readonly (string Name, string[] Related)[] Links =
    {
        // ---------- Games -> characters, places, viruses, organizations ----------
        ("Resident Evil", new[] { "Chris Redfield", "Jill Valentine", "Albert Wesker", "Barry Burton", "Rebecca Chambers",
                                  "Spencer Mansion", "T-Virus", "Umbrella Corporation", "S.T.A.R.S." }),
        ("Resident Evil Zero", new[] { "Rebecca Chambers", "Albert Wesker", "Progenitor Virus", "Umbrella Corporation" }),
        ("Resident Evil 2", new[] { "Leon S. Kennedy", "Claire Redfield", "Ada Wong", "William Birkin", "Sherry Birkin", "Mr. X",
                                    "Raccoon City", "Raccoon Police Department", "G-Virus", "T-Virus", "Umbrella Corporation" }),
        ("Resident Evil 3", new[] { "Jill Valentine", "Carlos Oliveira", "Nemesis", "Raccoon City", "T-Virus", "Umbrella Corporation" }),
        ("Resident Evil Code: Veronica", new[] { "Claire Redfield", "Chris Redfield", "Albert Wesker", "Rockfort Island",
                                                 "T-Veronica Virus", "Umbrella Corporation" }),
        ("Resident Evil 4", new[] { "Leon S. Kennedy", "Ada Wong", "Las Plagas", "Los Illuminados" }),
        ("Resident Evil 5", new[] { "Chris Redfield", "Jill Valentine", "Albert Wesker", "BSAA", "Tricell", "Uroboros Virus" }),
        ("Resident Evil 6", new[] { "Leon S. Kennedy", "Chris Redfield", "Ada Wong", "Sherry Birkin", "C-Virus" }),
        ("Resident Evil 7", new[] { "Ethan Winters", "Baker Estate", "The Mold" }),
        ("Resident Evil Village", new[] { "Ethan Winters", "Lady Dimitrescu", "Chris Redfield", "Castle Dimitrescu", "Cadou" }),

        // ---------- Characters, places and viruses among themselves ----------
        ("Chris Redfield", new[] { "Claire Redfield", "S.T.A.R.S.", "BSAA" }),
        ("Jill Valentine", new[] { "S.T.A.R.S.", "BSAA", "Nemesis" }),
        ("Albert Wesker", new[] { "S.T.A.R.S.", "Umbrella Corporation" }),
        ("Barry Burton", new[] { "S.T.A.R.S." }),
        ("Rebecca Chambers", new[] { "S.T.A.R.S." }),
        ("Leon S. Kennedy", new[] { "Ada Wong", "Raccoon Police Department" }),
        ("William Birkin", new[] { "Sherry Birkin", "G-Virus", "Umbrella Corporation" }),
        ("Nemesis", new[] { "Umbrella Corporation" }),
        ("Mr. X", new[] { "Umbrella Corporation", "Raccoon Police Department" }),
        ("Carlos Oliveira", new[] { "Umbrella Corporation" }),
        ("Spencer Mansion", new[] { "Umbrella Corporation" }),
        ("Raccoon City", new[] { "Raccoon Police Department", "Umbrella Corporation" }),
        ("Umbrella Corporation", new[] { "T-Virus", "G-Virus", "T-Veronica Virus", "Progenitor Virus" }),
        ("Progenitor Virus", new[] { "T-Virus" }),
        ("Lady Dimitrescu", new[] { "Castle Dimitrescu", "Cadou" }),
        ("Tricell", new[] { "Uroboros Virus" }),
        ("Los Illuminados", new[] { "Las Plagas" }),
    };

    public static void Seed(ApplicationDbContext db)
    {
        var idByName = db.Entries
            .Select(e => new { e.Id, e.Name })
            .ToList()
            .GroupBy(e => e.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Id, StringComparer.OrdinalIgnoreCase);

        var existing = db.EntryRelations
            .Select(r => new { r.EntryId, r.RelatedEntryId })
            .ToList()
            .Select(r => (r.EntryId, r.RelatedEntryId))
            .ToHashSet();

        var missing = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        var toAdd = new List<EntryRelation>();

        foreach (var (hub, others) in Links)
        {
            if (!idByName.TryGetValue(hub, out var hubId))
            {
                missing.Add(hub);
                continue;
            }

            foreach (var other in others)
            {
                if (!idByName.TryGetValue(other, out var otherId))
                {
                    missing.Add(other);
                    continue;
                }
                if (otherId == hubId) continue;

                var pair = (Math.Min(hubId, otherId), Math.Max(hubId, otherId));
                if (existing.Add(pair))
                    toAdd.Add(new EntryRelation { EntryId = pair.Item1, RelatedEntryId = pair.Item2 });
            }
        }

        if (toAdd.Count > 0)
        {
            db.EntryRelations.AddRange(toAdd);
            db.SaveChanges();
        }

        if (missing.Count > 0)
            Console.WriteLine("RelationSeeder: entries not found by name -> " + string.Join(", ", missing));
    }
}
