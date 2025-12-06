// CvSite.Service/Services/GitHubService.cs

using CvSite.Service.DTOs;
using CvSite.Service.Interfaces;
using Octokit;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using CvSite.Service.Configurations;
using System.Text;

namespace CvSite.Service.Services
{
    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client;
        private readonly IOptions<GitHubOptions> _options;

        public GitHubService(IOptions<GitHubOptions> options)
        {
            _options = options;

            _client = new GitHubClient(new ProductHeaderValue("CvSite-Api-Portfolio"))
            {
                Credentials = new Credentials(_options.Value.Token)
            };
        }

        protected GitHubClient GetClient() => _client;
        protected string GetUsername() => _options.Value.Username;


        public async Task<IEnumerable<PortfolioItemDto>> GetPortfolioAsync()
        {
            var username = GetUsername();

            if (string.IsNullOrEmpty(username))
            {
                throw new InvalidOperationException("GitHub Username is not configured in User Secrets.");
            }

            var repositories = await _client.Repository.GetAllForUser(username);

            var portfolioItems = new List<PortfolioItemDto>();

            foreach (var repo in repositories.Where(r => !r.Fork))
            {
                IDictionary<string, long> languages = new Dictionary<string, long>();

                try
                {
                    // טיפול בשגיאת 404 והמרת הנתונים הנכונה
                    languages = (await _client.Repository.GetAllLanguages(repo.Owner.Login, repo.Name))
                                    .ToDictionary(l => l.Name, l => l.NumberOfBytes);
                }
                catch (Octokit.NotFoundException)
                {
                    Console.WriteLine($"Warning: Repository {repo.Owner.Login}/{repo.Name} languages not found (404). Skipping this repository.");
                    continue;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error fetching repo {repo.Name}: {ex.Message}. Skipping.");
                    continue;
                }

                var pullRequests = await _client.PullRequest.GetAllForRepository(repo.Owner.Login, repo.Name, new ApiOptions { PageSize = 100 });

                portfolioItems.Add(new PortfolioItemDto
                {
                    Name = repo.Name,
                    Description = repo.Description,
                    RepoUrl = repo.HtmlUrl,
                    HomepageUrl = repo.Homepage,
                    StarsCount = repo.StargazersCount,
                    PullRequestsCount = pullRequests.Count,
                    LastCommitDate = repo.PushedAt?.UtcDateTime ?? DateTime.MinValue,
                    LanguageStats = languages
                });
            }

            return portfolioItems;
        }

        public async Task<IEnumerable<SearchItemDto>> SearchRepositoriesAsync(string? repoName, string? language, string? username)
        {
            var queryBuilder = new StringBuilder();

            // 1. הוספת מונח החיפוש הראשי (repoName) או מחרוזת ריקה
            // אנו משתמשים במחרוזת ריקה ולא ב-'*', ונשלח רק את המשתמש/שפה.
            if (!string.IsNullOrEmpty(repoName))
            {
                queryBuilder.Append(repoName);
            }

            // 2. הוספת סינון לפי שם משתמש (user)
            if (!string.IsNullOrEmpty(username))
            {
                // הוספת מרווח לפני הסינון אם כבר יש משהו ב-queryBuilder
                if (queryBuilder.Length > 0)
                {
                    queryBuilder.Append(" ");
                }
                // Octokit/GitHub מצפים לפורמט: q=term+user:username
                queryBuilder.Append($"user:{username}");
            }

            // 3. הוספת סינון לפי שפה (language)
            if (!string.IsNullOrEmpty(language))
            {
                // הוספת מרווח לפני הסינון אם כבר יש משהו ב-queryBuilder
                if (queryBuilder.Length > 0)
                {
                    queryBuilder.Append(" ");
                }
                // Octokit/GitHub מצפים לפורמט: q=term+language:languageName
                queryBuilder.Append($"language:{language}");
            }

            // *** בדיקת קצה: אם השאילתה עדיין ריקה (כל הפרמטרים null), נשתמש ב-'*' ***
            // זה יבטיח שלא תהיה שגיאת 'String cannot be empty' אם המשתמש לוחץ Execute ללא פרמטרים כלל.
            var finalQuery = queryBuilder.ToString().Trim();
            if (string.IsNullOrEmpty(finalQuery))
            {
                finalQuery = "*";
            }

            var request = new SearchRepositoriesRequest(finalQuery);

            var result = await _client.Search.SearchRepo(request);

            return result.Items.Select(item => new SearchItemDto
            {
                Name = item.Name,
                Description = item.Description,
                RepoUrl = item.HtmlUrl,
                StarsCount = item.StargazersCount,
                LastCommitDate = item.PushedAt?.UtcDateTime ?? DateTime.MinValue
            }).ToList();
        }
    }
}