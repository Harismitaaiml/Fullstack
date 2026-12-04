import axios from 'axios';
import { clearSession, getToken } from '../services/session';

/**
 * One shared Axios instance for every API call.
 *  - request interceptor: adds "Authorization: Bearer <JWT>"
 *  - response interceptor: on 401 (token missing/expired) logs out and goes to the login page
 */
// EF Core Database First endpoints of the shared API
const client = axios.create({ baseURL: '/api/dbfirst' });

client.interceptors.request.use((config) => {
    const token = getToken();
    if (token) {
        config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
});

client.interceptors.response.use(
    (response) => response,
    (error) => {
        const url = (error.config && error.config.url) || '';
        if (error.response && error.response.status === 401 && !url.includes('/auth/login')) {
            clearSession();
            window.location.hash = '#/login';
        }
        return Promise.reject(error);
    }
);

export default client;
