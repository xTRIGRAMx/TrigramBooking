import { useAuth } from './context/AuthContext'
import './App.css'
import { Login } from './pages/Login';

export default function App() {
    const { user } = useAuth();
    if (user === null) {
        return <Login />
    }
    return <p>Welcome, {user.userName}</p>;
}
