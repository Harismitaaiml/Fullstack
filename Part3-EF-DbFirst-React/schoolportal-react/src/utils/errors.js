/** Turns an Axios error into a message a user can read. */
export function messageFrom(error, fallback) {
    const response = error && error.response;
    if (response && response.data && response.data.message) return response.data.message;
    if (response && response.status === 403) return 'You do not have permission to do that.';
    if (response && response.status === 404) return 'That course no longer exists.';
    return fallback;
}
