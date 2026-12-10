namespace StefansDrumCorner.Web.Models.Content
{
    public class CategoryHierarchyUpdate
    {
        public int Id { get; set; }

        public int? ParentCategoryId { get; set; }

        public int DisplayOrder { get; set; }
    }
}