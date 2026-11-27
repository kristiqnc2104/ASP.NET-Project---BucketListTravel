using BucketListTravel.Data.Configurations;
using BucketListTravel.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BucketListTravel.Data
{
    public class BucketListTravelDbContext : IdentityDbContext<IdentityUser>
    {
        public BucketListTravelDbContext(DbContextOptions<BucketListTravelDbContext> options)
            : base(options)
        {
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Destination> Destinations { get; set; }
        public DbSet<BucketListEntry> BucketListEntries { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<ChecklistItem> ChecklistItems { get; set; }

        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var catalogSeedConfiguration = new CatalogSeedConfiguration();
            modelBuilder.ApplyConfiguration<Category>(catalogSeedConfiguration);
            modelBuilder.ApplyConfiguration<Destination>(catalogSeedConfiguration);

            

            modelBuilder.Entity<BucketListEntry>()
                .HasOne(e => e.Destination)
                .WithMany(d => d.BucketListEntries)
                .HasForeignKey(e => e.DestinationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BucketListEntry>()
                .HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .IsRequired()
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<BucketListEntry>()
                .HasIndex(e => new { e.UserId, e.DestinationId })
                .IsUnique();

            modelBuilder.Entity<Destination>()
                .HasOne(d => d.Owner)
                .WithMany()
                .HasForeignKey(d => d.OwnerId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Destination>()
                .HasQueryFilter(destination => !destination.IsDeleted);

            modelBuilder.Entity<BucketListEntry>()
                .HasQueryFilter(e => !e.Destination.IsDeleted);

            modelBuilder.Entity<Review>()
                .ToTable(t => t.HasCheckConstraint("CK_Reviews_Rating", "[Rating] >= 1 AND [Rating] <= 5"));

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Destination)
                .WithMany(d => d.Reviews)
                .HasForeignKey(r => r.DestinationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Author)
                .WithMany()
                .HasForeignKey(r => r.AuthorId)
                .IsRequired()
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Review>()
                .HasIndex(r => new { r.AuthorId, r.DestinationId })
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            modelBuilder.Entity<Review>()
                .HasQueryFilter(r => !r.IsDeleted && !r.Destination.IsDeleted);

            modelBuilder.Entity<ChecklistItem>()
                .HasOne(c => c.BucketListEntry)
                .WithMany(e => e.ChecklistItems)
                .HasForeignKey(c => c.BucketListEntryId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChecklistItem>()
                .HasQueryFilter(c => !c.BucketListEntry.Destination.IsDeleted);
        }
    }
}
