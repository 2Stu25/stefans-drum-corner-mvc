
namespace StefansDrumCorner.Web.Models.Content
{
    public enum SectionContentBlockType
    {
        Heading,
        Text,
        Image,
       
        Video,
        Document
    }

    public class SectionContentBlock
    {
        public int Id { get; set; }

        public int CategoryId { get; set; }

        public ContentCategory Category { get; set; } = null!;

        public SectionContentBlockType BlockType { get; set; }

        public string? Title { get; set; }

        public string? TextContent { get; set; }

        public int? MediaAssetId { get; set; }

        public MediaAsset? MediaAsset { get; set; }

        public int DisplayOrder { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
