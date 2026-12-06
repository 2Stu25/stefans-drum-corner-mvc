
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StefansDrumCorner.Web.Data;
using StefansDrumCorner.Web.Models.Content;

namespace StefansDrumCorner.Web.Controllers
{
    public class PracticeLabController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PracticeLabController(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            var parentCategory = await _context.ContentCategories
                .Include(c => c.Image)
                .FirstOrDefaultAsync(c =>
                    c.Slug == "practice-lab" &&
                    c.IsActive);

            if (parentCategory == null)
                return NotFound();

            var subCategories = await _context.ContentCategories
                .Include(c => c.Image)
                .Where(c =>
                    c.ParentCategoryId == parentCategory.Id &&
                    c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.Name)
                .ToListAsync();

            var categoryIds = subCategories
                .Select(c => c.Id)
                .Append(parentCategory.Id)
                .ToList();

            var contentItems = await _context.ContentItems
                .Where(item =>
                    item.CategoryId.HasValue &&
                    categoryIds.Contains(item.CategoryId.Value) &&
                    item.Status == ContentStatus.Published)
                .Include(item => item.ContentMedia)
                    .ThenInclude(media => media.MediaAsset)
                .OrderBy(item => item.DisplayOrder)
                .ThenBy(item => item.Title)
                .ToListAsync();

            ViewBag.Category = parentCategory;
            ViewBag.SubCategories = subCategories;
            ViewBag.ContentItems = contentItems;

            return View();
        }



        [HttpGet("/PracticeLab/{slug}")]
        public async Task<IActionResult> Category(string slug)
        {
            // Find the main Practice Lab category.
            var parentCategory = await _context.ContentCategories
                .Include(c => c.Image)
                .FirstOrDefaultAsync(c =>
                    c.Slug == "practice-lab" &&
                    c.IsActive);

            if (parentCategory == null)
                return NotFound();

            // Find the requested subcategory.
            var category = await _context.ContentCategories
                .Include(c => c.Image)
                .FirstOrDefaultAsync(c =>
                    c.Slug == slug &&
                    c.ParentCategoryId == parentCategory.Id &&
                    c.IsActive);

            if (category == null)
                return NotFound();

            // Load published content belonging to this subcategory.
            var contentItems = await _context.ContentItems
                .Where(item =>
                    item.CategoryId == category.Id &&
                    item.Status == ContentStatus.Published)
                .Include(item => item.ContentMedia)
                    .ThenInclude(media => media.MediaAsset)
                .OrderBy(item => item.DisplayOrder)
                .ThenBy(item => item.Title)
                .ToListAsync();

            ViewBag.ParentCategory = parentCategory;
            ViewBag.Category = category;
            ViewBag.ContentItems = contentItems;

            // Open a Razor view named after the category slug.
            return View(category.Slug);
        }


    }
}
