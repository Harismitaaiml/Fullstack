jest.mock('../api/client', () => ({
    __esModule: true,
    default: { get: jest.fn(), post: jest.fn(), put: jest.fn(), delete: jest.fn() }
}));

import client from '../api/client';
import * as courseService from '../services/courseService';

const SAMPLE = [
    { courseId: 1, title: 'Database Systems', credits: 4 },
    { courseId: 2, title: 'Web API Development', credits: 3 }
];

describe('courseService', () => {
    beforeEach(() => jest.clearAllMocks());

    test('getAll returns the list from a successful response', async () => {
        client.get.mockResolvedValue({ data: SAMPLE });

        const courses = await courseService.getAll();

        expect(client.get).toHaveBeenCalledWith('/courses');
        expect(courses).toHaveLength(2);
    });

    test('create POSTs the new course', async () => {
        const body = { title: 'Physics', description: 'Mechanics', credits: 4 };
        client.post.mockResolvedValue({ data: { courseId: 9, ...body } });

        const created = await courseService.create(body);

        expect(client.post).toHaveBeenCalledWith('/courses', body);
        expect(created.courseId).toBe(9);
    });

    test('update and remove call the right URLs', async () => {
        client.put.mockResolvedValue({ data: '' });
        client.delete.mockResolvedValue({ data: '' });

        await courseService.update(5, { title: 'X', credits: 2 });
        await courseService.remove(5);

        expect(client.put).toHaveBeenCalledWith('/courses/5', { title: 'X', credits: 2 });
        expect(client.delete).toHaveBeenCalledWith('/courses/5');
    });

    test('a 500 error becomes the server message', async () => {
        client.get.mockRejectedValue({ response: { status: 500, data: { message: 'A database error occurred. Please try again later.' } } });

        await expect(courseService.getAll()).rejects.toThrow('A database error occurred');
    });

    test('a 403 error becomes a permission message', async () => {
        client.delete.mockRejectedValue({ response: { status: 403, data: '' } });

        await expect(courseService.remove(1)).rejects.toThrow('You do not have permission to do that.');
    });
});
