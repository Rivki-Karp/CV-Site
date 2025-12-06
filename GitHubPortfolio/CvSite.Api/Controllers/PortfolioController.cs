// CvSite.Api/Controllers/PortfolioController.cs

using CvSite.Service.DTOs;
using CvSite.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq; // נדרש עבור .Any()
using System.Threading.Tasks;

[ApiController]
// ה-Route הסטנדרטי עבור קונטרולר בשם PortfolioController
[Route("api/[controller]")]
public class PortfolioController : ControllerBase
{
    private readonly IGitHubService _gitHubService;

    public PortfolioController(IGitHubService gitHubService)
    {
        // המופע המוזרק הוא CachedGitHubService המעוצב
        _gitHubService = gitHubService;
    }

    /// <summary>
    /// שליפת פורטפוליו הפרויקטים (Repositories) של המשתמש, כולל נתוני מטמון.
    /// </summary>
    /// <returns>רשימה של פריטי פורטפוליו.</returns>
    [HttpGet] // Route מלא: GET /api/Portfolio
    public async Task<ActionResult<IEnumerable<PortfolioItemDto>>> GetPortfolio()
    {
        var portfolio = await _gitHubService.GetPortfolioAsync();

        if (portfolio == null || !portfolio.Any())
        {
            // אם אין נתונים, החזר 404
            return NotFound("Portfolio items could not be retrieved. Check GitHub configuration and connection.");
        }

        return Ok(portfolio);
    }
}