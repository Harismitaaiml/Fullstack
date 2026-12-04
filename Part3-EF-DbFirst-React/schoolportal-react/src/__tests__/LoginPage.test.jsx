jest.mock('../api/client', () => ({ __esModule: true, default: {} }));
jest.mock('../services/authService');

import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import LoginPage from '../components/LoginPage';
import { login } from '../services/authService';

function renderLogin(initialEntry = '/login', onLogin = jest.fn()) {
    render(
        <MemoryRouter initialEntries={[initialEntry]} future={{ v7_startTransition: true, v7_relativeSplatPath: true }}>
            <Routes>
                <Route path="/login" element={<LoginPage onLogin={onLogin} />} />
                <Route path="/courses" element={<div>Courses page</div>} />
            </Routes>
        </MemoryRouter>
    );
    return onLogin;
}

describe('LoginPage', () => {
    beforeEach(() => jest.clearAllMocks());

    test('successful login calls the API and goes to the courses page', async () => {
        login.mockResolvedValue({ token: 'jwt', role: 'Student' });
        const user = userEvent.setup();
        const onLogin = renderLogin();

        await user.type(screen.getByLabelText('Email'), 'student@school.com');
        await user.type(screen.getByLabelText('Password'), 'Student@123');
        await user.click(screen.getByRole('button', { name: 'Log in' }));

        expect(await screen.findByText('Courses page')).toBeInTheDocument();
        expect(login).toHaveBeenCalledWith('student@school.com', 'Student@123');
        expect(onLogin).toHaveBeenCalled();
    });

    test('failed login shows the error and stays on the page', async () => {
        login.mockRejectedValue(new Error('Invalid email or password.'));
        const user = userEvent.setup();
        renderLogin();

        await user.type(screen.getByLabelText('Email'), 'student@school.com');
        await user.type(screen.getByLabelText('Password'), 'nope');
        await user.click(screen.getByRole('button', { name: 'Log in' }));

        expect(await screen.findByRole('alert')).toHaveTextContent('Invalid email or password.');
        expect(screen.queryByText('Courses page')).not.toBeInTheDocument();
    });

    test('shows the "account created" message passed from the register page', () => {
        renderLogin({ pathname: '/login', state: { message: 'Account created. You can log in now.' } });

        expect(screen.getByText('Account created. You can log in now.')).toBeInTheDocument();
    });
});
