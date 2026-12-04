import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { register } from '../services/authService';
import AuthHero from './AuthHero';

export default function RegisterPage() {
    const navigate = useNavigate();
    const [form, setForm] = useState({ name: '', dateOfBirth: '', designation: 'Student', email: '', password: '' });
    const [error, setError] = useState(null);
    const [busy, setBusy] = useState(false);

    const change = (field) => (e) => setForm({ ...form, [field]: e.target.value });

    async function handleSubmit(event) {
        event.preventDefault();
        setError(null);
        setBusy(true);
        try {
            await register(form);   // dateOfBirth is already "yyyy-MM-dd" from the date input
            navigate('/login', { state: { message: 'Account created. You can log in now.' } });
        } catch (err) {
            setError(err.message);
            setBusy(false);
        }
    }

    return (
        <div className="auth">
            <AuthHero heading="Get started in a minute" text="Sign up as a Student or a Teacher with your school email." />

            <section className="card auth-card">
                <h1>Create an account</h1>
                <p className="subtitle">All fields are required.</p>

                <form id="register-form" onSubmit={handleSubmit}>
                    <label htmlFor="reg-name">Name</label>
                    <input id="reg-name" value={form.name} onChange={change('name')} required maxLength={100} />

                    <label htmlFor="reg-dob">Date of birth</label>
                    <input id="reg-dob" type="date" value={form.dateOfBirth} onChange={change('dateOfBirth')} required />

                    <label htmlFor="reg-designation">Designation</label>
                    <select id="reg-designation" value={form.designation} onChange={change('designation')}>
                        <option value="Student">Student</option>
                        <option value="Teacher">Teacher</option>
                    </select>

                    <label htmlFor="reg-email">Email</label>
                    <input id="reg-email" type="email" value={form.email} onChange={change('email')} required
                           placeholder="you@school.com" />

                    <label htmlFor="reg-password">Password (min 6 characters)</label>
                    <input id="reg-password" type="password" value={form.password} onChange={change('password')}
                           required minLength={6} />

                    {error && <p id="reg-error" role="alert" className="alert alert-error">{error}</p>}

                    <button id="reg-submit" type="submit" className="btn btn-primary" disabled={busy}>Register</button>
                </form>

                <p className="auth-footer">Already registered? <Link to="/login">Log in</Link></p>
            </section>
        </div>
    );
}
