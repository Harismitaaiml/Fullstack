import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { HashRouter } from 'react-router-dom';
import App from './App';
import './index.css';

// HashRouter (#/login, #/courses) works on IIS Express without any server rewrite rules.
createRoot(document.getElementById('root')).render(
    <StrictMode>
        <HashRouter future={{ v7_startTransition: true, v7_relativeSplatPath: true }}>
            <App />
        </HashRouter>
    </StrictMode>
);
