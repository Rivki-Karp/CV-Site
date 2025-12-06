// CvSite.Service/Services/CachedGitHubService.cs (הקוד המלא והמעודכן)

using CvSite.Service.DTOs;
using CvSite.Service.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Octokit;
using System.Linq;
using CvSite.Service.Configurations;

namespace CvSite.Service.Services
{
    public class CachedGitHubService : GitHubService, IGitHubService
    {
        private readonly IGitHubService _decorated;
        private readonly IMemoryCache _memoryCache;

        private readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(30);
        private const string PortfolioCacheKey = "PortfolioCache";

        public CachedGitHubService(IGitHubService decorated, IOptions<GitHubOptions> options, IMemoryCache memoryCache)
            : base(options)
        {
            _decorated = decorated;
            _memoryCache = memoryCache;
        }

        public new async Task<IEnumerable<PortfolioItemDto>> GetPortfolioAsync()
        {
            if (_memoryCache.TryGetValue(PortfolioCacheKey, out IEnumerable<PortfolioItemDto> cachedPortfolio) && cachedPortfolio != null && cachedPortfolio.Any())
            {
                var username = GetUsername();
                var client = GetClient();

                try
                {
                    // *** התיקון הסופי ל-CS1501: העברת ארגומנט אחד בלבד (ApiOptions) ***
                    // הנחה: המתודה GetAll משתמשת בשם המשתמש של ה-Client הנוכחי
                    var events = await client.Activity.Events.GetAll(new ApiOptions { PageSize = 1 });
                    var lastEventTime = events.FirstOrDefault()?.CreatedAt.UtcDateTime;

                    if (lastEventTime.HasValue)
                    {
                        var lastRepoUpdate = cachedPortfolio.Max(item => item.LastCommitDate);

                        if (lastEventTime.Value > lastRepoUpdate)
                        {
                            _memoryCache.Remove(PortfolioCacheKey);
                        }
                        else
                        {
                            return cachedPortfolio;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error checking GitHub events: {ex.Message}. Using existing cached data.");
                    return cachedPortfolio;
                }
            }

            var portfolio = await _decorated.GetPortfolioAsync();

            if (portfolio != null)
            {
                _memoryCache.Set(PortfolioCacheKey, portfolio, CacheDuration);
            }

            return portfolio;
        }

        public new Task<IEnumerable<SearchItemDto>> SearchRepositoriesAsync(string? repoName, string? language, string? username)
        {
            return _decorated.SearchRepositoriesAsync(repoName, language, username);
        }
    }
}