using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using PrimeVideo.Data;

namespace PrimeVideo.Controllers;

[Authorize]
public class CatalogController : Controller
{
    private const int PageSize = 24;
    private readonly PrimeVideoContext _context;

    public CatalogController(PrimeVideoContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        page = Math.Max(page, 1);
        var query = _context.Contents.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(content =>
                EF.Functions.ILike(content.Title, $"%{term}%") ||
                EF.Functions.ILike(content.ContentType, $"%{term}%"));
        }

        var totalCount = await query.CountAsync();
        var contents = await query
            .OrderBy(content => content.Title)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        ViewBag.Search = search;
        ViewBag.Page = page;
        ViewBag.PageCount = (int)Math.Ceiling(totalCount / (double)PageSize);
        ViewBag.TotalCount = totalCount;
        return View(contents);
    }

    public async Task<IActionResult> Details(int id)
    {
        var content = await _context.Contents
            .AsNoTracking()
            .Include(item => item.Genres)
            .Include(item => item.Countries)
            .Include(item => item.ContentPeople)
                .ThenInclude(credit => credit.Person)
            .FirstOrDefaultAsync(item => item.Id == id);

        return content is null ? NotFound() : View(content);
    }
}
