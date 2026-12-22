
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

        // Dedicated Gear Room URL:
        // /GearRoom
        [HttpGet("/GearRoom")]
        public async Task<IActionResult> GearRoom()
        {
            return await LoadCategory("gear-room");
        }

        // Dedicated Drum Kit URL:
        // /GearRoom/DrumKit
        [HttpGet("/GearRoom/DrumKit")]
        public async Task<IActionResult> DrumKit()
        {
            return await LoadCategory("drum-kit");
        }


        private async Task<IActionResult> LoadCategory(string slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                return NotFound();
            }

            var category = await _context.ContentCategories
                .Include(c => c.Image)
                .Include(c => c.HeroImage)

                // Specifications belonging to the category itself
                .Include(c => c.EquipmentSpecifications
                    .OrderBy(spec => spec.DisplayOrder))

                .Include(c => c.SubCategories
                    .Where(s => s.IsActive))
                .ThenInclude(s => s.Image)

                .Include(c => c.SubCategories
                    .Where(s => s.IsActive))
                .ThenInclude(s => s.EquipmentSpecifications
                    .OrderBy(spec => spec.DisplayOrder))

                .Include(c => c.SubCategories
                    .Where(s => s.IsActive))
                .ThenInclude(s => s.SubCategories
                    .Where(sub => sub.IsActive))
                .ThenInclude(sub => sub.Image)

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

            if (string.Equals(
                category.Slug,
                "drum-kit",
                StringComparison.OrdinalIgnoreCase))
            {
                return View("~/Views/GearRoom/DrumKit.cshtml", category);
            }

            if (string.Equals(
                category.Slug,
                "gear-room",
                StringComparison.OrdinalIgnoreCase))
            {
                return View("~/Views/GearRoom/Index.cshtml", category);
            }

            return View("~/Views/Category/Details.cshtml", category);
        }
    }
}