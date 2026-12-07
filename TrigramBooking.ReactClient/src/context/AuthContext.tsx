import type { ApiResponse, AuthDto, LoginRequest } from "../api/types";
import { login as loginRequest } from "../api/auth";
import { useState, createContext, type ReactNode, useContext, useEffect } from "react";
import { clearToken, setOnUnauthorized } from "../api/client";

interface AuthContextType {
    user: AuthDto | null;
    login: (request: LoginRequest) => Promise<ApiResponse<AuthDto>>;
    logout: () => void;
}
const AuthContext = createContext<AuthContextType | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
    const [user, setState] = useState<AuthDto | null>(null);

    useEffect(
        () => {
            setOnUnauthorized(() => {
                clearToken();
                setState(null);
            })
        }
        , []);

    async function login(request: LoginRequest) {
        const response = await loginRequest(request);
        if (response.success && response.data != null) {
            setState(response.data);
        }
        return response;
    }

    function logout() {
        clearToken();
        setState(null);
    }

    return (
        <AuthContext.Provider value={{ user, login, logout }}>
            {children}
        </AuthContext.Provider>
    )
}

export function useAuth() {
    const ctx = useContext(AuthContext);
    if (ctx === null) {
        throw new Error("UseAuth must be used inside an AuthProvider");
    }
    return ctx;
}