// src/components/PortfolioList.tsx (מעודכן לשימוש ב-CSS Modules)

import React, { useState, useEffect } from 'react';

// ייבוא קלאסים סקופטיים מתוך קובץ ה-CSS Modules
import styles from '../styles/AppStyles.module.css'; 
import type { LanguageStats, PortfolioItemDto } from '../models/dtos';

const API_BASE_URL = 'http://localhost:5158/api/Portfolio';

// רכיב משנה לכרטיס פורטפוליו (DRY)
const PortfolioCard: React.FC<{ item: PortfolioItemDto }> = ({ item }) => {
    
    // פונקציית עזר להצגת סטטיסטיקות שפות
    const renderLanguageStats = (stats: LanguageStats) => {
        // חישוב סה"כ הבתים כדי לחשב אחוזים
        const totalBytes = Object.values(stats).reduce((a, b) => a + b, 0);
        return (
            <div style={{ marginTop: '16px' }}>
                <h4 style={{ margin: '0 0 5px 0', fontSize: '1em', color: '#6c757d' }}>Main Languages:</h4>
                <div className={styles.languageStat}>
                    {Object.entries(stats).map(([lang, bytes]) => {
                        const percentage = ((bytes / totalBytes) * 100).toFixed(1);
                        return (
                            <span 
                                key={lang}
                                className={styles.langBadge} // קלאס מתוך AppStyles.module.css
                            >
                                {lang} ({percentage}%)
                            </span>
                        );
                    })}
                </div>
            </div>
        );
    };

    return (
        <div 
             className={styles.card} // קלאס מתוך AppStyles.module.css
             // שימוש ב-onMouseEnter/Leave למימוש אפקט ריחוף בסיסי
             onMouseEnter={(e) => (e.currentTarget as HTMLElement).style.transform = 'translateY(-3px)'}
             onMouseLeave={(e) => (e.currentTarget as HTMLElement).style.transform = 'translateY(0)'}
        >
            <h3 style={{ margin: '0 0 5px 0', fontWeight: 'bold' }}>
                <a href={item.repoUrl} target="_blank" rel="noopener noreferrer" style={{ color: '#007bff', textDecoration: 'none' }}>
                    {item.name}
                </a>
            </h3>
            <p style={{ margin: '0 0 10px 0', color: '#6c757d', minHeight: '40px' }}>
                {item.description || 'No description provided.'}
            </p>
            <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: '0.9em', color: '#6c757d', borderTop: '1px dashed #f8f9fa', paddingTop: '8px' }}>
                <span>⭐️ {item.starsCount} Stars</span>
                <span>🗓️ {new Date(item.lastCommitDate).toLocaleDateString()}</span>
            </div>
            {renderLanguageStats(item.languageStats)}
        </div>
    );
};

const PortfolioList: React.FC = () => {
    const [portfolio, setPortfolio] = useState<PortfolioItemDto[]>([]);
    const [isLoading, setIsLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);
    
    // *** מצב חדש לניהול פתיחה/סגירה ***
    const [isOpen, setIsOpen] = useState<boolean>(true); // מתחיל פתוח כברירת מחדל

    useEffect(() => {
        const fetchPortfolio = async () => {
            try {
                const response = await fetch(API_BASE_URL);
                if (!response.ok) throw new Error(`HTTP error! status: ${response.status}`);
                const data: PortfolioItemDto[] = await response.json();
                setPortfolio(data);
            } catch (err) {
                setError('Failed to fetch portfolio data.');
                console.error(err);
            } finally {
                setIsLoading(false);
            }
        };
        // מתחיל לטעון ברגע שהרכיב נטען (מאפשר לחיפוש להופיע מיד)
        fetchPortfolio();
    }, []);

    // פונקציית טוגל (Toggle) פשוטה
    const handleToggle = () => {
        setIsOpen(!isOpen);
    };

    // 1. מצב טעינה: הצג הודעת טעינה קטנה.
    if (isLoading) {
        // הרכיב מחזיר רק הודעת טעינה, כך שרכיב החיפוש נשאר למעלה.
        return <div style={{ padding: '24px', textAlign: 'center', color: '#007bff' }}>Loading portfolio data...</div>;
    }

    // 2. מצב שגיאה
    if (error) {
        return <div style={{ padding: '24px', color: 'red', textAlign: 'center' }}>Error: {error}</div>;
    }

    // קביעת טקסט הכפתור והאייקון
    const buttonText = isOpen ? 'סגור רשימה' : 'פתח רשימה';
    const arrowIcon = isOpen ? '▲' : '▼';

    return (
        // שימוש ב-mainContainer כדי לקבל עיצוב רקע ו-font-family גלובליים
        <div className={styles.mainContainer} style={{ padding: '24px' }}> 
            
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <h2 className={styles.heading} style={{ borderBottom: 'none', marginBottom: '0' }}>My GitHub Portfolio</h2>
                
                {/* כפתור פתיחה/סגירה */}
                <button 
                    onClick={handleToggle}
                    className={styles.button}
                    style={{ display: 'flex', alignItems: 'center', gap: '5px' }}
                >
                    {arrowIcon} {buttonText}
                </button>
            </div>
            
            <p style={{ marginTop: '5px', marginBottom: '24px', color: '#6c757d' }}>({portfolio.length} Repositories)</p>

            {/* *** הצגת התוכן רק אם isOpen הוא true (מחיקת שטח) *** */}
            {isOpen && (
                <div className={styles.gridContainer}>
                    {portfolio.map((item) => (
                        <PortfolioCard key={item.name} item={item} />
                    ))}
                </div>
            )}
        </div>
    );
};

export default PortfolioList;