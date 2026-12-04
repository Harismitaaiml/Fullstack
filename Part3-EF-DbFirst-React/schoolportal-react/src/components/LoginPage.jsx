import { useState } from 'react';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import { login } from '../services/authService';
import AuthHero from './AuthHero';

export default function LoginPage({ onLogin }) {
    const navigate = useNavigate();
    const location = useLocation();
    const info = location.state && location.state.message;

    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [error, setError] = useState(null);
    const [busy, setBusy] = useState(false);

    async function handleSubmit(event) {
        event.preventDefault();
        setError(null);
        setBusy(true);
        try {
            await login(email, password);
            if (onLogin) onLogin();
            navigate('/courses');
        } catch (err) {
            setError(err.message);
            setBusy(false);
        }
    }

    return (
        <div className="auth">
            <AuthHero heading="Your school, all in one place" text="Check your courses and credits anytime, from any device." />

            <section className="card auth-card">
                <h1>Log in</h1>
                <p className="subtitle">Use the email you registered with.</p>
                {info && <p id="login-info" className="alert alert-ok">{info}</p>}

                <form id="login-form" onSubmit={handleSubmit}>
                    <label htmlFor="login-email">Email</label>
                    <input id="login-email" type="email" value={email} required placeholder="you@school.com"
                           autoComplete="username" onChange={(e) => setEmail(e.target.value)} />

                    <label htmlFor="login-password">Password</label>
                    <input id="login-password" type="password" value={password} required
                           autoComplete="current-password" onChange={(e) => setPassword(e.target.value)} />

                    {error && <p id="login-error" role="alert" className="alert alert-error">{error}</p>}

                    <button id="login-submit" type="submit" className="btn btn-primary" disabled={busy}>
                        {busy ? 'Logging in...' : 'Log in'}
                    </button>
                </form>

                <p className="auth-footer">No account? <Link to="/register">Register here</Link></p>
            </section>
        </div>
    );
}
