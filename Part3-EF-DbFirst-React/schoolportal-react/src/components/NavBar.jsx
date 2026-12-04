import { useNavigate } from 'react-router-dom';
import { logout } from '../services/authService';
import { isLoggedIn } from '../services/session';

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
            <span className="brand">School Portal</span>
            <span className="spacer" />
            {loggedIn && (
                <span className="who">
                    <span id="nav-user">{session.name}</span>
                    <span id="nav-role" className={`badge ${session.role === 'Teacher' ? 'badge-teacher' : 'badge-student'}`}>
                        {session.role}
                    </span>
                    <button id="logout-button" className="btn btn-light" onClick={handleLogout}>
                        Log out
                    </button>
                </span>
            )}
        </header>
    );
}
