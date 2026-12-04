// Shared test helpers (loaded before the specs).

var SESSION_KEY = 'schoolPortal.part1.session';

/** Pretends a user is logged in by writing a session into localStorage. */
function loginAs(role) {
    var inOneHour = new Date(Date.now() + 60 * 60 * 1000).toISOString();
    window.localStorage.setItem(SESSION_KEY, JSON.stringify({
        token: 'test-token-' + role,
        name: 'Test ' + role,
        email: role.toLowerCase() + '@school.com',
        role: role,
        expiresAt: inOneHour
    }));
}

function clearSession() {
    window.localStorage.removeItem(SESSION_KEY);
}

var SAMPLE_COURSES = [
    { courseId: 1, title: 'Database Systems', description: 'SQL and design', credits: 4 },
    { courseId: 2, title: 'Web API Development', description: 'ASP.NET Core', credits: 3 }
];
