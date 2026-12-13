namespace ResidentEvil.Models
{
    /// <summary>
    /// A link between two entries (for example a character and a game).
    /// Each pair is stored once, with the smaller Id in EntryId, and shown on both pages.
    /// </summary>
    public class EntryRelation
    {
        public int EntryId { get; set; }
        public Entry Entry { get; set; } = null!;

        public int RelatedEntryId { get; set; }
        public Entry RelatedEntry { get; set; } = null!;
    }
}
