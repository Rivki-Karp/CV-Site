// CvSite.Api/Controllers/SearchController.cs

using CvSite.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private readonly IGitHubService _gitHubService;

    public SearchController(IGitHubService gitHubService)
    {
        _gitHubService = gitHubService;
    }

    /// <summary>
    /// מבצע חיפוש ב-GitHub בכל המאגרים הציבוריים.
    /// הפרמטרים הם אופציונליים וניתן לסנן לפי שם, שפה ושם משתמש.
    /// </summary>
    /// <param name="repoName">שם המאגר לחיפוש (אופציונלי).</param>
    /// <param name="language">שפת הפיתוח (אופציונלי, למשל: CSharp, JavaScript).</param>
    /// <param name="username">שם משתמש/ארגון (אופציונלי).</param>
    /// <returns>רשימת מאגרים ציבוריים התואמים לקריטריונים.</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchRepositories(
        [FromQuery] string? repoName,
        [FromQuery] string? language,
        [FromQuery] string? username)
    {
        var results = await _gitHubService.SearchRepositoriesAsync(repoName, language, username);
        return Ok(results);
    }
}