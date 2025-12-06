// CvSite.Service/DTOs/PortfolioItemDto.cs

using System;
using System.Collections.Generic;

namespace CvSite.Service.DTOs
{
    public class PortfolioItemDto
    {
        // *** הוספת סימן שאלה (?) לטיפול ב-CS8618 ***
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? RepoUrl { get; set; }
        public string? HomepageUrl { get; set; }
        public int StarsCount { get; set; }
        public int PullRequestsCount { get; set; }
        public DateTime LastCommitDate { get; set; }

        // *** הוספת סימן שאלה (?) ואתחול ברירת מחדל לטיפול ב-CS8618 ***
        public IDictionary<string, long>? LanguageStats { get; set; } = new Dictionary<string, long>();
    }

    public class SearchItemDto : PortfolioItemDto
    {
        // *** הוספת סימן שאלה (?) לטיפול ב-CS8618 ***
        public string? OwnerUsername { get; set; }
    }
}