// CvSite.Service/DTOs/SearchItemDto.cs

public class SearchItemDto
{
    // מודלים אלו צריכים להיות מאותחלים ב-new או להכיל required/סימן שאלה
    // כדי להיפטר מהאזהרות, אך לצורך התיקון המיידי אנו שומרים על המבנה הפשוט
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string RepoUrl { get; set; } = string.Empty;
    public int StarsCount { get; set; }
    public DateTime LastCommitDate { get; set; }
}