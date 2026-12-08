import { useState, type SyntheticEvent } from "react";
import { useAuth } from "../context/AuthContext";

export function Login() {
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [message, setMessage] = useState("");
    const { login } = useAuth();

    async function handleSubmit(e: SyntheticEvent) {
        e.preventDefault();
        setMessage("");

        const result = await login({ email, password });
        if (!result.success) {
            setMessage(result.errorMessage ?? "Something went wrong.");
        }
    }

    return (
        <form onSubmit={handleSubmit}>
            <input
                type="email"
                placeholder="Email"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
            />
            <input
                type="password"
                placeholder="Password"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
            />
            <button type="submit">Login</button>
            {message !== "" && <p>{message}</p>}
        </form>
    );
}