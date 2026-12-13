using ResidentEvil.Models;

namespace ResidentEvil.Data;

/// <summary>
/// Day 2 content: inserts characters, locations, viruses and organizations.
/// Safe to run many times: an entry is only added if no entry with the same Name exists.
/// ReleaseYear holds the release date of the game where the subject first appears.
/// </summary>
public static class ContentSeeder
{
    public static void Seed(ApplicationDbContext db)
    {
        var existing = db.Set<Entry>()
            .Select(e => e.Name)
            .ToList()
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var toAdd = Build().Where(e => !existing.Contains(e.Name)).ToList();
        if (toAdd.Count == 0) return;

        db.Set<Entry>().AddRange(toAdd);
        db.SaveChanges();
    }

    private static Entry E(string name, string category, string platform, DateTime date, string description) => new()
    {
        Name = name,
        Category = category,
        Platform = platform,
        ReleaseYear = date,
        PageName = "Details",
        Description = description,
        IsFeatured = false
    };

    private static List<Entry> Build()
    {
        var re1 = new DateTime(1996, 3, 22);
        var re0 = new DateTime(2002, 11, 12);
        var re2 = new DateTime(1998, 1, 21);
        var re3 = new DateTime(1999, 9, 22);
        var cv = new DateTime(2000, 2, 3);
        var re4 = new DateTime(2005, 1, 11);
        var re5 = new DateTime(2009, 3, 5);
        var re6 = new DateTime(2012, 10, 2);
        var re7 = new DateTime(2017, 1, 24);
        var re8 = new DateTime(2021, 5, 7);

        return new List<Entry>
        {
            // ---------- Characters (Platform = affiliation) ----------
            E("Chris Redfield", "Character", "S.T.A.R.S. / BSAA", re1,
              "Chris Redfield is a former Air Force pilot and a member of S.T.A.R.S. Alpha Team. He survived the Spencer Mansion incident and spent the following years fighting Umbrella and later bioterrorism as a founding member of the BSAA. He is the older brother of Claire Redfield and one of the central heroes of the series."),
            E("Jill Valentine", "Character", "S.T.A.R.S. / BSAA", re1,
              "Jill Valentine is a S.T.A.R.S. Alpha Team member, a former military operative and an expert in lock picking. She survived the Spencer Mansion, then escaped Raccoon City while hunted by Nemesis. She later worked against Umbrella and joined the BSAA."),
            E("Albert Wesker", "Character", "S.T.A.R.S. / Umbrella Corporation", re1,
              "Albert Wesker is the captain of S.T.A.R.S. Alpha Team, who secretly works for Umbrella and betrays his own team at the Spencer Mansion. After being infected with a virus he gains superhuman abilities and becomes the main antagonist across many games, pursuing his own plans for humanity."),
            E("Barry Burton", "Character", "S.T.A.R.S.", re1,
              "Barry Burton is the weapons specialist of S.T.A.R.S. Alpha Team, known for his Colt Python magnum and his loyalty to his family. He helps Jill Valentine during the Spencer Mansion incident while carrying a secret of his own."),
            E("Rebecca Chambers", "Character", "S.T.A.R.S.", re1,
              "Rebecca Chambers is the youngest member of S.T.A.R.S. Bravo Team and its combat medic. Despite her age she is a skilled field medic and chemist, and she survives the Mansion incident alongside Chris Redfield."),
            E("Leon S. Kennedy", "Character", "Raccoon Police Department / U.S. Government", re2,
              "Leon S. Kennedy is a rookie police officer who arrives in Raccoon City on the night of the outbreak. He later becomes a U.S. government agent and takes on missions such as rescuing the President's daughter in Resident Evil 4."),
            E("Claire Redfield", "Character", "Civilian / TerraSave", re2,
              "Claire Redfield is a college student who comes to Raccoon City searching for her brother Chris. She escapes the outbreak with Leon and Sherry, and later works with the humanitarian organization TerraSave."),
            E("Ada Wong", "Character", "Independent spy", re2,
              "Ada Wong is a mysterious spy with ties to Leon Kennedy, who always seems to appear when a bioweapon is involved. Her true loyalties change from mission to mission, and she is one of the most enigmatic characters of the franchise."),
            E("William Birkin", "Character", "Umbrella Corporation", re2,
              "William Birkin is an Umbrella researcher and the creator of the G-Virus. After he is gunned down by Umbrella forces and injects himself with his own creation, he mutates into a monster that pursues his daughter through Raccoon City."),
            E("Sherry Birkin", "Character", "Civilian / U.S. Government", re2,
              "Sherry Birkin is the young daughter of William and Annette Birkin. She is infected with a G-Virus embryo, is protected by Claire Redfield during the Raccoon City outbreak, and later becomes an agent in her own right."),
            E("Mr. X", "Character", "Umbrella Corporation", re2,
              "Mr. X, officially a T-103 Tyrant, is a relentless bioweapon sent to retrieve the G-Virus sample. It stalks the survivors through the Raccoon Police Department, and the sound of its footsteps became one of the series' trademarks."),
            E("Nemesis", "Character", "Umbrella Corporation", re3,
              "Nemesis is a Tyrant-type bioweapon created by Umbrella to eliminate the surviving members of S.T.A.R.S. Armed with heavy weapons and the ability to learn, it chases Jill Valentine throughout Raccoon City."),
            E("Carlos Oliveira", "Character", "Umbrella Biohazard Countermeasure Service", re3,
              "Carlos Oliveira is a mercenary of the Umbrella Biohazard Countermeasure Service who is sent into Raccoon City. He helps Jill Valentine escape the city and he disagrees with the company's actions."),
            E("Ethan Winters", "Character", "Civilian", re7,
              "Ethan Winters is an ordinary man who enters the Baker estate in Louisiana to find his missing wife Mia. He later returns as the protagonist of Resident Evil Village, fighting to rescue his daughter."),
            E("Lady Dimitrescu", "Character", "House Dimitrescu", re8,
              "Lady Alcina Dimitrescu is the towering lord of Castle Dimitrescu in Resident Evil Village. She serves Mother Miranda and became one of the most recognizable characters of the series."),

            // ---------- Locations (Platform = first appearance) ----------
            E("Spencer Mansion", "Location", "Resident Evil (1996)", re1,
              "The Spencer Mansion is a hidden estate in the Arklay Mountains built by Oswell E. Spencer. Behind its elegant rooms lies an Umbrella research facility, and it is where the Mansion incident of 1998 takes place, the first big event of the series."),
            E("Raccoon City", "Location", "Resident Evil 2 (1998)", re2,
              "Raccoon City is the Midwestern American city where Umbrella had its headquarters. After the T-Virus spread through the population it was destroyed by a government missile strike in October 1998."),
            E("Raccoon Police Department", "Location", "Resident Evil 2 (1998)", re2,
              "The Raccoon Police Department building, a converted museum, was the base of S.T.A.R.S. and the first stop for survivors in Resident Evil 2. Its halls, puzzles and hidden passages are among the most iconic places in the series."),
            E("Rockfort Island", "Location", "Resident Evil Code: Veronica (2000)", cv,
              "Rockfort Island is a remote island owned by Umbrella and used as a prison and research site. Claire Redfield is imprisoned there at the start of Resident Evil Code: Veronica."),
            E("Baker Estate", "Location", "Resident Evil 7 (2017)", re7,
              "The Baker Estate is a decaying plantation in Dulvey, Louisiana, home of the infected Baker family. It is the main setting of Resident Evil 7 and the place where Ethan Winters searches for his wife."),
            E("Castle Dimitrescu", "Location", "Resident Evil Village (2021)", re8,
              "Castle Dimitrescu is a gothic fortress overlooking a remote European village, home of Lady Dimitrescu and her daughters. It is the first major location Ethan Winters must survive in Resident Evil Village."),

            // ---------- Viruses (Platform = first appearance) ----------
            E("Progenitor Virus", "Virus", "Resident Evil Zero (2002)", re0,
              "The Progenitor Virus is the ancestor of most of the series' viruses. It was derived from a rare flower and studied by the founders of Umbrella, and it later led to the creation of the T-Virus."),
            E("T-Virus", "Virus", "Resident Evil (1996)", re1,
              "The T-Virus is Umbrella's most infamous bioweapon, developed from the Progenitor Virus. It reanimates the dead and mutates living creatures, and it caused the Mansion incident and the Raccoon City outbreak."),
            E("G-Virus", "Virus", "Resident Evil 2 (1998)", re2,
              "The G-Virus was created by William Birkin and causes constant, extreme mutation in its host. It can also implant an embryo into another living body, and it is the cause of the Birkin creature in Resident Evil 2."),
            E("T-Veronica Virus", "Virus", "Resident Evil Code: Veronica (2000)", cv,
              "The T-Veronica Virus was developed by the Ashford family from the Progenitor Virus and queen ant DNA. It creates powerful hosts that retain intelligence, and it is central to the story of Code: Veronica."),
            E("Las Plagas", "Virus", "Resident Evil 4 (2005)", re4,
              "Las Plagas is a parasite that infects the host's nervous system and allows it to be controlled. It was used by the Los Illuminados cult in the village of Resident Evil 4."),
            E("Uroboros Virus", "Virus", "Resident Evil 5 (2009)", re5,
              "The Uroboros Virus is a mutagen created by Albert Wesker and developed with Tricell. It is capable of creating a stronger form of life, but it is lethal to most who are exposed to it."),
            E("C-Virus", "Virus", "Resident Evil 6 (2012)", re6,
              "The C-Virus is a bioweapon used by the terrorist group Neo-Umbrella. It transforms its hosts into powerful creatures and was the cause of outbreaks in several cities in Resident Evil 6."),
            E("The Mold", "Virus", "Resident Evil 7 (2017)", re7,
              "The Mold is a fungus-like organism created by the bioweapon Eveline. It spreads through the Baker family and the estate, regenerating and mutating its victims."),
            E("Cadou", "Virus", "Resident Evil Village (2021)", re8,
              "Cadou is a parasite connected to the Megamycete and used by Mother Miranda to transform people in the village. It produces the lycans, vampires and other creatures of Resident Evil Village."),

            // ---------- Organizations (Platform = first appearance) ----------
            E("Umbrella Corporation", "Organization", "Resident Evil (1996)", re1,
              "Umbrella Corporation was a global pharmaceutical company that secretly developed bioweapons. Its experiments led to the T-Virus outbreaks in the Arklay Mountains and Raccoon City, and its eventual collapse is the starting point of much of the series."),
            E("S.T.A.R.S.", "Organization", "Resident Evil (1996)", re1,
              "S.T.A.R.S. (Special Tactics and Rescue Service) was an elite police unit of the Raccoon Police Department. Alpha and Bravo Teams were sent to investigate disappearances in the Arklay Mountains, where they found the Spencer Mansion."),
            E("BSAA", "Organization", "Resident Evil 5 (2009)", re5,
              "The BSAA (Bioterrorism Security Assessment Alliance) is an international organization founded to fight bioterrorism after the fall of Umbrella. Chris Redfield and Jill Valentine are among its best-known members."),
            E("Tricell", "Organization", "Resident Evil 5 (2009)", re5,
              "Tricell is a pharmaceutical company that rose after the fall of Umbrella. In Resident Evil 5 it is involved in the Uroboros project, working with Albert Wesker."),
            E("Los Illuminados", "Organization", "Resident Evil 4 (2005)", re4,
              "Los Illuminados is a cult in rural Spain led by Osmund Saddler that uses Las Plagas to control its followers. Leon S. Kennedy confronts it during his mission to rescue Ashley Graham in Resident Evil 4.")
        };
    }
}
