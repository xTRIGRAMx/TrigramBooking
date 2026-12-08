import { useAuth } from './context/AuthContext'
import './App.css'
import { Login } from './pages/Login';
//import { Resources } from './pages/Resources';
import { Bookings } from './pages/Booking';

export default function App() {
    const { user } = useAuth();
    if (user === null) {
        return <Login />
    }
    return (
        <div>
            <p>Welcome, {user.userName}</p>

            <Bookings />
        </div>

    );
}