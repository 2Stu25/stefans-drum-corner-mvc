
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StefansDrumCorner.Web.Data;
using StefansDrumCorner.Web.Models.Content;

namespace StefansDrumCorner.Web.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Standard category URL:
        // /Category/Details?slug=videos
        public async Task<IActionResult> Details(string slug)
        {
            return await LoadCategory(slug);
        }

        // Dedicated Videos URL:
        // /Videos
        [HttpGet("/Videos")]
        public async Task<IActionResult> Videos()
        {
            return await LoadCategory("videos");
        }

        private async Task<IActionResult> LoadCategory(string slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                return NotFound();
            }

            var category = await _context.ContentCategories
                .Include(c => c.Image)
                .Include(c => c.SubCategories
                    .Where(s => s.IsActive))
                .FirstOrDefaultAsync(c =>
                    c.Slug == slug &&
                    c.IsActive);

            if (category == null)
            {
                return NotFound();
            }

            var contentItems = await _context.ContentItems
                .Where(item =>
                    item.CategoryId == category.Id &&
                    item.Status == ContentStatus.Published)
                .Include(item => item.ContentMedia)
                    .ThenInclude(media => media.MediaAsset)
                .OrderBy(item => item.DisplayOrder)
                .ThenBy(item => item.Title)
                .ToListAsync();

            ViewBag.ContentItems = contentItems;

            if (string.Equals(
                category.Slug,
                "videos",
                StringComparison.OrdinalIgnoreCase))
            {
                return View("~/Views/Videos/Index.cshtml", category);
            }

            return View("~/Views/Category/Details.cshtml", category);
        }
    }
}
