import { Navigate } from 'react-router-dom';
import { isLoggedIn } from '../services/session';

/** Shows the page only to logged-in users; everyone else goes to /login. */
export default function ProtectedRoute({ children }) {
    return isLoggedIn() ? children : <Navigate to="/login" replace />;
}
