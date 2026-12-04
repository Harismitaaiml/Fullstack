// The Axios client is mocked with Jest, so no real HTTP request is ever made.
jest.mock('../api/client', () => ({
    __esModule: true,
    default: { get: jest.fn(), post: jest.fn(), put: jest.fn(), delete: jest.fn() }
}));

import client from '../api/client';
import { login, logout, register } from '../services/authService';
import { getToken, isLoggedIn, isTeacher } from '../services/session';

const inOneHour = () => new Date(Date.now() + 3600000).toISOString();

describe('authService', () => {
    beforeEach(() => {
        localStorage.clear();
        jest.clearAllMocks();
    });

    test('login success stores the JWT and the role', async () => {
        // Arrange
        client.post.mockResolvedValue({
            data: { token: 'jwt-abc', name: 'Asha', email: 'teacher@school.com', role: 'Teacher', expiresAt: inOneHour() }
        });

        // Act
        await login('teacher@school.com', 'Teacher@123');

        // Assert
        expect(client.post).toHaveBeenCalledWith('/auth/login', { email: 'teacher@school.com', password: 'Teacher@123' });
        expect(getToken()).toBe('jwt-abc');
        expect(isLoggedIn()).toBe(true);
        expect(isTeacher()).toBe(true);
    });

    test('login failure throws the server message and stores nothing', async () => {
        client.post.mockRejectedValue({ response: { status: 401, data: { message: 'Invalid email or password.' } } });

        await expect(login('x@school.com', 'wrong')).rejects.toThrow('Invalid email or password.');
        expect(getToken()).toBeNull();
        expect(isLoggedIn()).toBe(false);
    });

    test('login with no server response uses a fallback message', async () => {
        client.post.mockRejectedValue(new Error('Network Error'));   // no .response

        await expect(login('a@b.com', 'x')).rejects.toThrow('Login failed. Please try again.');
    });

    test('register with a taken email throws the 409 message', async () => {
        client.post.mockRejectedValue({ response: { status: 409, data: { message: 'An account with this email already exists.' } } });

        await expect(register({ email: 'teacher@school.com' })).rejects.toThrow('already exists');
    });

    test('logout clears the stored session', async () => {
        client.post.mockResolvedValue({ data: { token: 't', role: 'Student', expiresAt: inOneHour() } });
        await login('s@school.com', 'pw');

        logout();

        expect(getToken()).toBeNull();
    });
});
