using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using PrimeVideo.Data;
using PrimeVideo.Models;

namespace PrimeVideo.Controllers;

[Authorize(Roles = "Administrador")]
public class ReportsController : Controller
{
    private readonly PrimeVideoContext _context;

    public ReportsController(PrimeVideoContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var contentByType = await _context.Contents
            .AsNoTracking()
            .GroupBy(content => content.ContentType)
            .Select(group => new ContentTypeReportRow
            {
                ContentType = group.Key,
                Count = group.Count()
            })
            .OrderByDescending(row => row.Count)
            .ThenBy(row => row.ContentType)
            .ToListAsync();

        var topReleaseYears = await _context.Contents
            .AsNoTracking()
            .Where(content => content.ReleaseYear.HasValue)
            .GroupBy(content => content.ReleaseYear!.Value)
            .Select(group => new ReleaseYearReportRow
            {
                ReleaseYear = group.Key,
                Count = group.Count()
            })
            .OrderByDescending(row => row.Count)
            .ThenByDescending(row => row.ReleaseYear)
            .Take(5)
            .ToListAsync();

        return View(new CatalogReportsViewModel
        {
            ContentByType = contentByType,
            TopReleaseYears = topReleaseYears
        });
    }
}
