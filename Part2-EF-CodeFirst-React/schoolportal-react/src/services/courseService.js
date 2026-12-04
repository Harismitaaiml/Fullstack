import client from '../api/client';
import { messageFrom } from '../utils/errors';

const FALLBACK = 'Something went wrong. Please try again.';

async function call(request) {
    try {
        const response = await request();
        return response.data;
    } catch (error) {
        throw new Error(messageFrom(error, FALLBACK));
    }
}

export const getAll = () => call(() => client.get('/courses'));
export const getById = (id) => call(() => client.get(`/courses/${id}`));
export const create = (course) => call(() => client.post('/courses', course));
export const update = (id, course) => call(() => client.put(`/courses/${id}`, course));
export const remove = (id) => call(() => client.delete(`/courses/${id}`));
