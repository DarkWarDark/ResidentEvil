using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ResidentEvil.Models; 

namespace ResidentEvil.Data
{
  
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Application tables (Identity tables come from IdentityDbContext)
        public DbSet<Entry> Entries { get; set; }
        public DbSet<Profiles> Profiles { get; set; }
        public DbSet<GalleryItem> GalleryItems { get; set; }
        public DbSet<EntryRelation> EntryRelations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<EntryRelation>(b =>
            {
                b.HasKey(r => new { r.EntryId, r.RelatedEntryId });
                b.HasOne(r => r.Entry).WithMany()
                    .HasForeignKey(r => r.EntryId).OnDelete(DeleteBehavior.Cascade);
                b.HasOne(r => r.RelatedEntry).WithMany()
                    .HasForeignKey(r => r.RelatedEntryId).OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}