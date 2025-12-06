// CvSite.Service/Interfaces/IGitHubService.cs

using System.Collections.Generic;
using System.Threading.Tasks;
using CvSite.Service.DTOs;

namespace CvSite.Service.Interfaces
{
    // *** הוספת public לנגישות ***
    public interface IGitHubService
    {
        // שליפת הפורטפוליו האישי
        Task<IEnumerable<PortfolioItemDto>> GetPortfolioAsync();

        // חיפוש repositories ציבוריים
        Task<IEnumerable<SearchItemDto>> SearchRepositoriesAsync(
            string repoName,
            string language,
            string username);
    }
}