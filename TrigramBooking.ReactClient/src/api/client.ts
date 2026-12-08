import type { ApiResponse } from "./types";

const BASE = "https://localhost:7260/api";

let accessToken: string | null = null;

export function setToken(token: string) {
    accessToken = token;
}

export function clearToken() {
    accessToken = null;
}

let onUnauthorized: (() => void) | null = null;

export function setOnUnauthorized(callback: () => void) {
    onUnauthorized = callback;
}

export async function request<T>(
    path: string,
    method: string,
    body?: unknown
): Promise<ApiResponse<T>> {
    try {
        const headers = new Headers();
        headers.append("Content-Type", "application/json");

        if (accessToken != null) {
            headers.append("Authorization", `Bearer ${accessToken}`);
        }
        const res = await fetch(BASE + path, {
            method,
            headers: headers,
            body: body !== undefined ? JSON.stringify(body) : undefined,
        });

        if (res.ok) {
            if (res.status === 204) {
                return {
                    success: true,
                    statusCode: res.status,
                    isNetworkError: false
                }
            }
            const data: T = await res.json();
            return { success: true, data, statusCode: res.status, isNetworkError: false };
        }

        if (res.status === 401 && onUnauthorized != null && accessToken != null) {
            onUnauthorized();
        }
        let errorMessage = "";

        try {
            const errorData = await res.json();

            errorMessage = errorData.message;
        }
        catch {
            // Keep the HTTP status text as the fallback.
        }
        return {
            success: false, statusCode: res.status, errorMessage: errorMessage || res.statusText || "Request failed", isNetworkError: false
        };

    }
    catch {
        return { success: false, errorMessage: "Cannot reach server", isNetworkError: true };
    }
}