
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StefansDrumCorner.Web.Models.Content;

namespace StefansDrumCorner.Web.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Content Manager tables
        public DbSet<ContentItem> ContentItems { get; set; }

        public DbSet<ContentCategory> ContentCategories { get; set; }

        public DbSet<MediaAsset> MediaAssets { get; set; }

        public DbSet<ContentMedia> ContentMedia { get; set; }
        public DbSet<ContentMediaGroup> ContentMediaGroups { get; set; }
        public DbSet<SectionContentBlock> SectionContentBlocks { get; set; }

        public DbSet<EquipmentSpecification> EquipmentSpecifications { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ContentItem -> ContentCategory
            builder.Entity<ContentItem>()
                .HasOne(c => c.Category)
                .WithMany()
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            // ContentCategory -> ParentCategory
            builder.Entity<ContentCategory>()
                .HasOne(c => c.ParentCategory)
                .WithMany(c => c.SubCategories)
                .HasForeignKey(c => c.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ContentCategory>()
                .HasOne(c => c.Image)
                .WithMany()
                .HasForeignKey(c => c.ImageId)
                .OnDelete(DeleteBehavior.SetNull);

            // ContentCategory -> HeroImage
            builder.Entity<ContentCategory>()
                .HasOne(c => c.HeroImage)
                .WithMany()
                .HasForeignKey(c => c.HeroImageId)
                .OnDelete(DeleteBehavior.NoAction);

            // ContentMedia -> ContentItem
            builder.Entity<ContentMedia>()
                .HasOne(cm => cm.ContentItem)
                .WithMany(c => c.ContentMedia)
                .HasForeignKey(cm => cm.ContentItemId)
                .OnDelete(DeleteBehavior.Cascade);

            // ContentMedia -> MediaAsset
            builder.Entity<ContentMedia>()
                .HasOne(cm => cm.MediaAsset)
                .WithMany()
                .HasForeignKey(cm => cm.MediaAssetId)
                .OnDelete(DeleteBehavior.Restrict);

            // ContentMediaGroup -> ContentItem
            builder.Entity<ContentMediaGroup>()
                .HasOne(g => g.ContentItem)
                .WithMany(c => c.ContentMediaGroups)
                .HasForeignKey(g => g.ContentItemId)
                .OnDelete(DeleteBehavior.Cascade);

            // ContentMedia -> ContentMediaGroup
            builder.Entity<ContentMedia>()
                .HasOne(cm => cm.Group)
                .WithMany(g => g.ContentMedia)
                .HasForeignKey(cm => cm.GroupId)
                .OnDelete(DeleteBehavior.NoAction);

            // SectionContentBlock -> ContentCategory
            builder.Entity<SectionContentBlock>()
                .HasOne(b => b.Category)
                .WithMany(c => c.SectionContentBlocks)
                .HasForeignKey(b => b.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            // SectionContentBlock -> MediaAsset
            builder.Entity<SectionContentBlock>()
                .HasOne(b => b.MediaAsset)
                .WithMany()
                .HasForeignKey(b => b.MediaAssetId)
                .OnDelete(DeleteBehavior.Restrict);

            // EquipmentSpecification -> ContentCategory
            builder.Entity<EquipmentSpecification>()
                .HasOne(s => s.Category)
                .WithMany(c => c.EquipmentSpecifications)
                .HasForeignKey(s => s.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);


            // Unique slug indexes
            builder.Entity<ContentItem>()
                .HasIndex(c => c.Slug)
                .IsUnique();

            builder.Entity<ContentCategory>()
                .HasIndex(c => c.Slug)
                .IsUnique();

        }
    }
}
