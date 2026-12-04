import { useState } from 'react';
import { Navigate, Route, Routes } from 'react-router-dom';
import NavBar from './components/NavBar';
import ProtectedRoute from './components/ProtectedRoute';
import LoginPage from './components/LoginPage';
import RegisterPage from './components/RegisterPage';
import CoursesPage from './components/CoursesPage';
import { getSession } from './services/session';

export default function App() {
    // Re-read the session after login/logout so the nav bar updates.
    const [session, setSession] = useState(getSession());
    const refreshSession = () => setSession(getSession());

    return (
        <>
            <NavBar session={session} onLogout={refreshSession} />
            <main className="container">
                <Routes>
                    <Route path="/login" element={<LoginPage onLogin={refreshSession} />} />
                    <Route path="/register" element={<RegisterPage />} />
                    <Route
                        path="/courses"
                        element={
                            <ProtectedRoute>
                                <CoursesPage />
                            </ProtectedRoute>
                        }
                    />
                    <Route path="*" element={<Navigate to="/courses" replace />} />
                </Routes>
            </main>
        </>
    );
}
