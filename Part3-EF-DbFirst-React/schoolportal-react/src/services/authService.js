import client from '../api/client';
import { clearSession, saveSession } from './session';
import { messageFrom } from '../utils/errors';

/** Calls POST /api/auth/login and stores the JWT. Throws an Error with a readable message. */
export async function login(email, password) {
    try {
        const { data } = await client.post('/auth/login', { email, password });
        saveSession(data);
        return data;
    } catch (error) {
        throw new Error(messageFrom(error, 'Login failed. Please try again.'));
    }
}

/** Calls POST /api/auth/register. */
export async function register(account) {
    try {
        const { data } = await client.post('/auth/register', account);
        return data;
    } catch (error) {
        throw new Error(messageFrom(error, 'Registration failed. Please try again.'));
    }
}

export function logout() {
    clearSession();
}
