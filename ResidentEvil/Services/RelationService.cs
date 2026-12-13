using Microsoft.EntityFrameworkCore;
using ResidentEvil.Data;
using ResidentEvil.Models;

namespace ResidentEvil.Services
{
    public interface IRelationService
    {
        Task<List<Entry>> GetRelatedAsync(int entryId);
        Task<List<int>> GetRelatedIdsAsync(int entryId);
        Task SetRelatedAsync(int entryId, IEnumerable<int>? relatedIds);
    }

    public class RelationService : IRelationService
    {
        private readonly ApplicationDbContext _db;

        public RelationService(ApplicationDbContext db)
        {
            _db = db;
        }

        // Ids of every entry linked to this one, whichever side of the pair it is on
        public async Task<List<int>> GetRelatedIdsAsync(int entryId) =>
            await _db.EntryRelations
                .Where(r => r.EntryId == entryId || r.RelatedEntryId == entryId)
                .Select(r => r.EntryId == entryId ? r.RelatedEntryId : r.EntryId)
                .ToListAsync();

        public async Task<List<Entry>> GetRelatedAsync(int entryId)
        {
            var ids = await GetRelatedIdsAsync(entryId);
            if (ids.Count == 0) return new List<Entry>();

            return await _db.Entries
                .Where(e => ids.Contains(e.Id))
                .OrderBy(e => e.ReleaseYear)
                .ThenBy(e => e.Name)
                .ToListAsync();
        }

        // Replaces the links of one entry with the given set (adds the missing, removes the rest)
        public async Task SetRelatedAsync(int entryId, IEnumerable<int>? relatedIds)
        {
            var requested = (relatedIds ?? Enumerable.Empty<int>())
                .Where(id => id != entryId)
                .Distinct()
                .ToList();

            // keep only ids that really exist
            var wanted = (await _db.Entries
                .Where(e => requested.Contains(e.Id))
                .Select(e => e.Id)
                .ToListAsync()).ToHashSet();

            var existing = await _db.EntryRelations
                .Where(r => r.EntryId == entryId || r.RelatedEntryId == entryId)
                .ToListAsync();

            var existingOther = new HashSet<int>();
            foreach (var rel in existing)
            {
                var other = rel.EntryId == entryId ? rel.RelatedEntryId : rel.EntryId;
                if (wanted.Contains(other)) existingOther.Add(other);
                else _db.EntryRelations.Remove(rel);
            }

            foreach (var id in wanted.Where(id => !existingOther.Contains(id)))
            {
                _db.EntryRelations.Add(new EntryRelation
                {
                    EntryId = Math.Min(entryId, id),
                    RelatedEntryId = Math.Max(entryId, id)
                });
            }

            await _db.SaveChangesAsync();
        }
    }
}
