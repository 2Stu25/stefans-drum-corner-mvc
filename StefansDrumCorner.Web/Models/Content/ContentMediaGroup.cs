
namespace StefansDrumCorner.Web.Models.Content
{
    public class ContentMediaGroup
    {
        public int Id { get; set; }

        public int ContentItemId { get; set; }

        public ContentItem ContentItem { get; set; } = null!;

        public string Title { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAtUtc { get; set; }

        public ICollection<ContentMedia> ContentMedia { get; set; }
            = new List<ContentMedia>();
    }
}
