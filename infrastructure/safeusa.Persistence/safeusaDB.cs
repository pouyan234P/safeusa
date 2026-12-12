using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using safeusa.domain;

namespace safeusa.Persistence
{
    public class safeusaDB : IdentityDbContext<User, Role, int, IdentityUserClaim<int>, UserRole, IdentityUserLogin<int>, IdentityRoleClaim<int>, IdentityUserToken<int>>
    {
        public safeusaDB(DbContextOptions<safeusaDB> options) : base(options)
        {

        }
        public DbSet<Item> items { get; set; }
        public DbSet<Recall> recalls { get; set; }
        public DbSet<RecallMatch> recallMatches { get; set; }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<Vin>()
                .HaveConversion<VinConverter>()
                .HaveMaxLength(Vin.Length);
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
<<<<<<< HEAD
=======

            // Runs ItemConfiguration, RecallConfiguration, RecallProductConfiguration and
            // RecallMatchConfiguration below. Without this line none of them are used.
            builder.ApplyConfigurationsFromAssembly(typeof(safeusaDB).Assembly);

            // MatchResolution is a value object stored as columns on RecallMatches, never its own table.
            builder.Owned<MatchResolution>();

>>>>>>> fb66dee1e818c1a8315d156a445b8670641d0779
            builder.Entity<UserRole>(userrole =>
            {
                userrole.HasKey(ur => new { ur.UserId, ur.RoleId });

                userrole.HasOne(ur => ur.Role)
                    .WithMany(r => r.UserRoles)
                    .HasForeignKey(ur => ur.RoleId)
                    .IsRequired();

                // Uses the existing UserId column (fixes the "UserId1 created in shadow state" warning).
                userrole.HasOne(ur => ur.User)
                    .WithMany(u => u.userRoles)
                    .HasForeignKey(ur => ur.UserId)
                    .IsRequired();
            });
        }

        public class ItemConfiguration : IEntityTypeConfiguration<Item>
        {
            public void Configure(EntityTypeBuilder<Item> b)
            {
                b.HasKey(x => x.Id);
                b.HasIndex(x => x.PublicId).IsUnique();

                b.Property(x => x.UserId).IsRequired();

                // Every item belongs to one user; a user has many items.
                b.HasOne(x => x.User)
                    .WithMany(u => u.Items)
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Restrict);   // deactivate users (CurrentStatus) instead of deleting them
                b.Property(x => x.Name).HasMaxLength(120).IsRequired();
                b.Property(x => x.Brand).HasMaxLength(100);
                b.Property(x => x.Model).HasMaxLength(100);
                b.Property(x => x.BrandNormalized).HasMaxLength(100);
                b.Property(x => x.ModelNormalized).HasMaxLength(100);
                // Vin value object <-> char(17). EF skips the converter for nulls.
                b.Property(x => x.Vin)
                    .HasConversion(v => v.Value, s => new Vin(s))
                    .HasMaxLength(Vin.Length)
                    .IsFixedLength();
                b.Property(x => x.Upc).HasMaxLength(14);
                b.Property(x => x.ModelNumber).HasMaxLength(100);
                b.Property(x => x.SerialNumber).HasMaxLength(100);
                b.Property(x => x.Category).HasConversion<int>();
                b.Property(x => x.AddedAt).HasDefaultValueSql("SYSUTCDATETIME()");

                // Hide removed items everywhere by default; use IgnoreQueryFilters() for history.
                b.HasQueryFilter(x => x.RemovedAt == null);

                b.HasIndex(x => x.UserId);
                b.HasIndex(x => x.Vin);
                b.HasIndex(x => x.Upc);
                b.HasIndex(x => x.ModelNumber);
                b.HasIndex(x => new { x.BrandNormalized, x.ModelNormalized, x.Year });
            }
        }

        public class RecallConfiguration : IEntityTypeConfiguration<Recall>
        {
            public void Configure(EntityTypeBuilder<Recall> b)
            {
                b.HasKey(x => x.Id);
                b.HasIndex(x => x.PublicId).IsUnique();

                // A re-sync can never insert the same recall twice.
                b.HasIndex(x => new { x.Source, x.ExternalId }).IsUnique();

                b.Property(x => x.ExternalId).HasMaxLength(64).IsRequired();
                b.Property(x => x.Title).HasMaxLength(500).IsRequired();
                b.Property(x => x.ManufacturerName).HasMaxLength(200);
                b.Property(x => x.DistributionStates).HasMaxLength(400);
                b.Property(x => x.SourceUrl).HasMaxLength(1000).IsRequired();
                b.Property(x => x.ImageUrl).HasMaxLength(1000);
                b.Property(x => x.ContentHash).HasMaxLength(64);
                b.Property(x => x.Source).HasConversion<int>();
                b.Property(x => x.Category).HasConversion<int>();
                b.Property(x => x.RiskLevel).HasConversion<int>();
                b.Property(x => x.Status).HasConversion<int>();

                b.HasIndex(x => x.RecallDate);
                b.HasIndex(x => new { x.Category, x.RecallDate });

                b.HasMany(x => x.Products)
                    .WithOne(p => p.Recall)
                    .HasForeignKey(p => p.RecallId)
                    .OnDelete(DeleteBehavior.Cascade);
            }
        }

        public class RecallProductConfiguration : IEntityTypeConfiguration<RecallProduct>
        {
            public void Configure(EntityTypeBuilder<RecallProduct> b)
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.Brand).HasMaxLength(100);
                b.Property(x => x.Model).HasMaxLength(100);
                b.Property(x => x.BrandNormalized).HasMaxLength(100);
                b.Property(x => x.ModelNormalized).HasMaxLength(100);
                b.Property(x => x.ModelNumber).HasMaxLength(100);
                b.Property(x => x.Upc).HasMaxLength(14);
                b.Property(x => x.ProductDescription).HasMaxLength(1000);

                b.HasIndex(x => x.Upc);
                b.HasIndex(x => x.ModelNumber);
                b.HasIndex(x => new { x.BrandNormalized, x.ModelNormalized });
            }
        }

        public class RecallMatchConfiguration : IEntityTypeConfiguration<RecallMatch>
        {
            public void Configure(EntityTypeBuilder<RecallMatch> b)
            {
                b.HasKey(x => x.Id);
                b.HasIndex(x => x.PublicId).IsUnique();

                // The match job can run again safely: one match per item per recall.
                b.HasIndex(x => new { x.ItemId, x.RecallId }).IsUnique();

                b.Property(x => x.Status).HasConversion<int>();
                b.Property(x => x.MatchedBy).HasConversion<int>();
                b.Property(x => x.MatchedAt).HasDefaultValueSql("SYSUTCDATETIME()");

                // EF writes the backing fields when loading, so the setters' rules don't re-run on reads.
                b.Property(x => x.RemindAt).UsePropertyAccessMode(PropertyAccessMode.Field);

                // Resolution value object -> columns on the RecallMatches table. All null = open.
                b.OwnsOne(x => x.Resolution, r =>
                {
                    r.Property(p => p.Status).HasColumnName("ResolutionStatus").HasConversion<int>().IsRequired();
                    r.Property(p => p.ResolvedAt).HasColumnName("ResolvedAt").IsRequired();
                    r.Property(p => p.FixedOn).HasColumnName("FixedOn");
                    r.Property(p => p.Note).HasColumnName("FixNote").HasMaxLength(MatchResolution.MaxNoteLength);
                });
                b.Navigation(x => x.Resolution).UsePropertyAccessMode(PropertyAccessMode.Field);

                b.HasOne(x => x.Item)
                    .WithMany(i => i.Matches)
                    .HasForeignKey(x => x.ItemId)
                    .OnDelete(DeleteBehavior.Restrict);   // items are soft-deleted; never lose history

                b.HasOne(x => x.Recall)
                    .WithMany(r => r.Matches)
                    .HasForeignKey(x => x.RecallId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.HasOne(x => x.RecallProduct)
                    .WithMany()
                    .HasForeignKey(x => x.RecallProductId)
                    .OnDelete(DeleteBehavior.NoAction);   // avoids multiple cascade paths in SQL Server

                // Same soft-delete filter as Item, so EF doesn't warn about required navigation + filter.
                b.HasQueryFilter(x => x.Item.RemovedAt == null);

                // Home screen: "open matches for this user's items"
                b.HasIndex(x => new { x.Status, x.NotifiedAt });
                b.HasIndex(x => x.RemindAt);
            }
        }
    }
}
