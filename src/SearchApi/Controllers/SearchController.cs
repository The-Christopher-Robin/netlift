using Microsoft.AspNetCore.Mvc;
using SearchApi.Models;
using System.Diagnostics;

namespace SearchApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private static readonly List<SearchHit> Catalog = new()
    {
        new SearchHit { Id = "prod-001", Title = "Wireless Mouse", Description = "Ergonomic wireless mouse", Type = "Product", Score = 1.0 },
        new SearchHit { Id = "prod-002", Title = "Mechanical Keyboard", Description = "RGB mechanical keyboard", Type = "Product", Score = 1.0 },
        new SearchHit { Id = "prod-003", Title = "USB-C Hub", Description = "7-port USB-C hub", Type = "Product", Score = 1.0 },
        new SearchHit { Id = "prod-004", Title = "Monitor Stand", Description = "Adjustable monitor stand", Type = "Product", Score = 1.0 },
        new SearchHit { Id = "prod-005", Title = "Webcam HD", Description = "1080p HD webcam", Type = "Product", Score = 1.0 }
    };

    [HttpGet]
    public ActionResult<SearchResponse> Search([FromQuery] string q = "", [FromQuery] int limit = 10)
    {
        var sw = Stopwatch.StartNew();
        var hits = string.IsNullOrWhiteSpace(q)
            ? Catalog
            : Catalog.Where(h =>
                h.Title.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                h.Description.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();

        sw.Stop();
        return Ok(new SearchResponse
        {
            Query = q,
            TotalResults = hits.Count,
            Hits = hits.Take(limit).ToList(),
            ElapsedMs = sw.ElapsedMilliseconds
        });
    }

    [HttpGet("suggest")]
    public ActionResult<SuggestResponse> Suggest([FromQuery] string q = "")
    {
        var suggestions = Catalog
            .Where(h => h.Title.Contains(q, StringComparison.OrdinalIgnoreCase))
            .Select(h => h.Title)
            .Take(5)
            .ToList();

        return Ok(new SuggestResponse { Query = q, Suggestions = suggestions });
    }
}
