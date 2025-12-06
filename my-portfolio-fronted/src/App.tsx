// src/App.tsx

import React from 'react';
import PortfolioList from './component/Portfolio';
import GitHubSearch from './component/GitHubSearch';
// נשתמש שוב בעיצובים המודולריים שלנו כדי לעטוף את האפליקציה כולה
import styles from './styles/AppStyles.module.css'; 

const App: React.FC = () => {
    
    return (
        // עיצוב כללי לכל האפליקציה
        <div className={styles.mainContainer}>
            
            <GitHubSearch /> 
            <hr style={{ margin: '30px 0', border: 'none', borderTop: '2px dotted #ced4da' }} />
            <PortfolioList />
            
        </div>
    );
};

export default App;