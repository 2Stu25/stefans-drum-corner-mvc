
namespace StefansDrumCorner.Web.Models.Content
{
    public class EquipmentSpecification
    {
        public int Id { get; set; }

        public int CategoryId { get; set; }

        public ContentCategory Category { get; set; } = null!;

        public string Label { get; set; } = string.Empty;

        public string Value { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
