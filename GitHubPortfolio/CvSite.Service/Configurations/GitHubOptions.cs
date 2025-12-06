// CvSite.Service/Configurations/GitHubOptions.cs

namespace CvSite.Service.Configurations
{
    public class GitHubOptions
    {
        public const string GitHub = "GitHub";

        // *** הוספת סימן שאלה (?) לטיפול ב-CS8618 ***
        public string? Username { get; set; }
        public string? Token { get; set; }
    }
}