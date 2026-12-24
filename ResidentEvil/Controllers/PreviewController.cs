using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResidentEvil.Data;
using ResidentEvil.Models;

namespace ResidentEvil.Controllers
{
    public class PreviewController : Controller
    {
        private readonly ApplicationDbContext _db;

        public PreviewController(ApplicationDbContext db) => _db = db;

        // Public data only: what the preview cards need.
        [HttpGet]
        public async Task<IActionResult> Entries() =>
            Json(await _db.Set<Entry>().AsNoTracking()
                .Select(e => new { e.Id, e.Name, e.Category, e.ImageUrl, e.Description, e.Platform, Year = e.ReleaseYear.Year })
                .ToListAsync());
    }
}