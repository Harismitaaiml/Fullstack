// Keeps the JWT and user info in localStorage.
export const SESSION_KEY = 'schoolPortal.part3.session';

export function saveSession(data) {
    localStorage.setItem(SESSION_KEY, JSON.stringify({
        token: data.token,
        name: data.name,
        email: data.email,
        role: data.role,
        expiresAt: data.expiresAt
    }));
}

export function getSession() {
    try {
        return JSON.parse(localStorage.getItem(SESSION_KEY)) || null;
    } catch (e) {
        return null;
    }
}

export function clearSession() {
    localStorage.removeItem(SESSION_KEY);
}

export function getToken() {
    const s = getSession();
    return s ? s.token : null;
}

export function getRole() {
    const s = getSession();
    return s ? s.role : null;
}

export function isLoggedIn() {
    const s = getSession();
    if (!s || !s.token) return false;
    if (s.expiresAt && new Date(s.expiresAt) <= new Date()) return false;
    return true;
}

export function isTeacher() {
    return getRole() === 'Teacher';
}
