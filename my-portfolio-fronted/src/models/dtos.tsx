export interface LanguageStats {
    [key: string]: number; // שם השפה (מחרוזת) ומספר הבתים (מספר)
}

/**
 * מודל המייצג פריט בפורטפוליו האישי (API: /api/Portfolio)
 */
export interface PortfolioItemDto {
    name: string;
    description: string | null; // null אם התיאור ריק ב-GitHub
    repoUrl: string;
    homepageUrl: string | null;
    starsCount: number;
    pullRequestsCount: number;
    lastCommitDate: string; // יגיע כ-ISO string (למשל: "2025-12-07T08:00:00Z")
    languageStats: LanguageStats;
}

/**
 * מודל המייצג תוצאת חיפוש ב-GitHub (API: /api/Search)
 */
export interface SearchItemDto {
    name: string;
    description: string | null;
    repoUrl: string;
    starsCount: number;
    lastCommitDate: string; // יגיע כ-ISO string
}