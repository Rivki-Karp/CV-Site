// src/components/GitHubSearch.tsx (מעודכן לשימוש ב-CSS Modules)

import React, { useState } from 'react';

// ייבוא קלאסים סקופטיים מתוך קובץ ה-CSS Modules
import styles from '../styles/AppStyles.module.css';  
import type { SearchItemDto } from '../models/dtos';

const API_SEARCH_URL = 'http://localhost:5158/api/Search';

const GitHubSearch: React.FC = () => {
    const [repoName, setRepoName] = useState('');
    const [language, setLanguage] = useState('');
    const [username, setUsername] = useState('');
    
    const [results, setResults] = useState<SearchItemDto[]>([]);
    const [isLoading, setIsLoading] = useState<boolean>(false);
    const [error, setError] = useState<string | null>(null);

    const handleSearch = async (e: React.FormEvent) => {
        e.preventDefault();
        setIsLoading(true);
        setError(null);
        setResults([]);

        try {
            const params = new URLSearchParams();
            if (repoName) params.append('repoName', repoName);
            if (language) params.append('language', language);
            if (username) params.append('username', username);

            if (params.toString() === '') {
                setError('Please enter at least one search criterion.');
                setIsLoading(false);
                return;
            }

            const url = `${API_SEARCH_URL}?${params.toString()}`;
            
            const response = await fetch(url);

            if (!response.ok) {
                throw new Error(`Search failed with status: ${response.status}`);
            }

            const data: SearchItemDto[] = await response.json();
            setResults(data);

        } catch (err) {
            setError('An error occurred during search. Check API connection.');
            console.error(err);
        } finally {
            setIsLoading(false);
        }
    };

    return (
        <div className={styles.mainContainer}>
            <h2 className={styles.heading}>GitHub Repository Search</h2>
            
            {/* טופס רספונסיבי מודרני המשתמש ב-CSS Modules */}
            <form onSubmit={handleSearch} className={styles.responsiveForm}>
                <input 
                    type="text" 
                    placeholder="Repo Name (e.g. cvsite)" 
                    value={repoName} 
                    onChange={(e) => setRepoName(e.target.value)}
                    className={styles.input}
                />
                <input 
                    type="text" 
                    placeholder="Language (e.g. CSharp)" 
                    value={language} 
                    onChange={(e) => setLanguage(e.target.value)}
                    className={styles.input}
                />
                <input 
                    type="text" 
                    placeholder="Username/Organization" 
                    value={username} 
                    onChange={(e) => setUsername(e.target.value)}
                    className={styles.input}
                />
                <button 
                    type="submit" 
                    disabled={isLoading}
                    className={styles.button}
                >
                    {isLoading ? 'Searching...' : 'Search'}
                </button>
            </form>

            {error && <div style={{ color: 'red', marginTop: '16px' }}>Error: {error}</div>}

            <h3 style={{ marginTop: '32px' }} className={styles.heading}>Search Results ({results.length})</h3>
            
            {results.length === 0 && !isLoading && !error && (
                <p style={{ color: '#6c757d' }}>No results found. Try a broader search.</p>
            )}

            <div className={styles.gridContainer} style={{ gridTemplateColumns: '1fr' }}>
                {results.map((item) => (
                    <div key={item.repoUrl} className={styles.card}>
                        <h4 style={{ margin: '0 0 5px 0' }}>
                            <a 
                                href={item.repoUrl} 
                                target="_blank" 
                                rel="noopener noreferrer" 
                                style={{ color: '#007bff', textDecoration: 'none' }}
                            >
                                {item.name}
                            </a>
                        </h4>
                        <p style={{ margin: '0 0 10px 0', color: '#6c757d', fontSize: '0.9em' }}>
                            {item.description || 'No description.'}
                        </p>
                        <small style={{ color: '#6c757d' }}>
                            ⭐️ {item.starsCount} | 🗓️ Last Commit: {new Date(item.lastCommitDate).toLocaleDateString()}
                        </small>
                    </div>
                ))}
            </div>
        </div>
    );
};

export default GitHubSearch;