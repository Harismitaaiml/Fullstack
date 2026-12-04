jest.mock('../api/client', () => ({ __esModule: true, default: {} }));
jest.mock('../services/courseService');

import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import CoursesPage from '../components/CoursesPage';
import * as courseService from '../services/courseService';
import { SESSION_KEY } from '../services/session';

const SAMPLE = [
    { courseId: 1, title: 'Database Systems', description: 'SQL and design', credits: 4 },
    { courseId: 2, title: 'Web API Development', description: 'ASP.NET Core', credits: 3 }
];

/** Pretends a user is logged in by writing a session into localStorage. */
function loginAs(role) {
    localStorage.setItem(SESSION_KEY, JSON.stringify({
        token: 'test-token', name: 'Test ' + role, role, expiresAt: new Date(Date.now() + 3600000).toISOString()
    }));
}

describe('CoursesPage', () => {
    beforeEach(() => {
        localStorage.clear();
        jest.clearAllMocks();
    });

    // ---------- API response handling ----------

    test('shows the courses returned by the API', async () => {
        loginAs('Student');
        courseService.getAll.mockResolvedValue(SAMPLE);

        render(<CoursesPage />);

        expect(await screen.findByText('Database Systems')).toBeInTheDocument();
        expect(screen.getByText('Web API Development')).toBeInTheDocument();
        expect(courseService.getAll).toHaveBeenCalledTimes(1);
    });

    test('shows an error message when the API fails', async () => {
        loginAs('Student');
        courseService.getAll.mockRejectedValue(new Error('A database error occurred. Please try again later.'));

        render(<CoursesPage />);

        expect(await screen.findByRole('alert')).toHaveTextContent('A database error occurred');
        expect(screen.queryByRole('table')).not.toBeInTheDocument();
    });

    // ---------- Role-based UI ----------

    test('Student sees a read-only list: no form, no Edit/Delete buttons', async () => {
        loginAs('Student');
        courseService.getAll.mockResolvedValue(SAMPLE);

        render(<CoursesPage />);
        await screen.findByText('Database Systems');

        expect(screen.getByText(/read-only mode/i)).toBeInTheDocument();
        expect(screen.queryByRole('button', { name: 'Add course' })).not.toBeInTheDocument();
        expect(screen.queryAllByRole('button', { name: /^Edit / })).toHaveLength(0);
        expect(screen.queryAllByRole('button', { name: /^Delete / })).toHaveLength(0);
    });

    test('Teacher sees the add form and Edit/Delete on every row', async () => {
        loginAs('Teacher');
        courseService.getAll.mockResolvedValue(SAMPLE);

        render(<CoursesPage />);
        await screen.findByText('Database Systems');

        expect(screen.queryByText(/read-only mode/i)).not.toBeInTheDocument();
        expect(screen.getByRole('button', { name: 'Add course' })).toBeInTheDocument();
        expect(screen.getAllByRole('button', { name: /^Edit / })).toHaveLength(2);
        expect(screen.getAllByRole('button', { name: /^Delete / })).toHaveLength(2);
    });

    // ---------- Teacher actions ----------

    test('Teacher can add a course: it is sent to the API and the list reloads', async () => {
        loginAs('Teacher');
        courseService.getAll
            .mockResolvedValueOnce([])
            .mockResolvedValueOnce([{ courseId: 3, title: 'Physics', description: '', credits: 4 }]);
        courseService.create.mockResolvedValue({ courseId: 3 });
        const user = userEvent.setup();

        render(<CoursesPage />);
        await screen.findByText('No courses yet.');
        await user.type(screen.getByLabelText('Title'), 'Physics');
        await user.clear(screen.getByLabelText('Credits (1-10)'));
        await user.type(screen.getByLabelText('Credits (1-10)'), '4');
        await user.click(screen.getByRole('button', { name: 'Add course' }));

        expect(await screen.findByText('Physics')).toBeInTheDocument();
        expect(courseService.create).toHaveBeenCalledWith({ title: 'Physics', description: '', credits: 4 });
        expect(courseService.getAll).toHaveBeenCalledTimes(2);
    });

    test('Teacher sees an error when a delete fails', async () => {
        loginAs('Teacher');
        courseService.getAll.mockResolvedValue(SAMPLE);
        courseService.remove.mockRejectedValue(new Error('That course no longer exists.'));
        const user = userEvent.setup();

        render(<CoursesPage />);
        await user.click(await screen.findByRole('button', { name: 'Delete Database Systems' }));

        expect(await screen.findByRole('alert')).toHaveTextContent('That course no longer exists.');
        await waitFor(() => expect(courseService.remove).toHaveBeenCalledWith(1));
    });
});
