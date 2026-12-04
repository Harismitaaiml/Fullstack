import { useNavigate } from 'react-router-dom';
import { logout } from '../services/authService';
import { isLoggedIn } from '../services/session';

function initials(name) {
    return (name || '?')
        .split(' ')
        .filter(Boolean)
        .slice(0, 2)
        .map((part) => part[0].toUpperCase())
        .join('');
}

export default function NavBar({ session, onLogout }) {
    const navigate = useNavigate();
    const loggedIn = session && isLoggedIn();

    function handleLogout() {
        logout();
        if (onLogout) onLogout();
        navigate('/login');
    }

    return (
        <header className="topbar">
            <div className="topbar-inner">
                <span className="brand">
                    <span className="brand-mark" aria-hidden="true">SP</span>
                    <span>School Portal</span>
                </span>
                <span className="spacer" />
                {loggedIn && (
                    <div className="who">
                        <span className="avatar" aria-hidden="true">{initials(session.name)}</span>
                        <span className="who-text">
                            <span id="nav-user" className="who-name">{session.name}</span>
                            <span id="nav-role" className={`badge ${session.role === 'Teacher' ? 'badge-teacher' : 'badge-student'}`}>
                                {session.role}
                            </span>
                        </span>
                        <button id="logout-button" className="btn btn-ghost btn-sm" onClick={handleLogout}>
                            Log out
                        </button>
                    </div>
                )}
            </div>
        </header>
    );
}
