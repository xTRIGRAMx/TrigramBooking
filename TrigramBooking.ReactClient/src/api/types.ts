export interface ApiResponse<T> {
    success : boolean;
    data? : T|null;
    errorMessage? : string;
    isNetworkError: boolean;
    statusCode?: number;
}

export interface AuthDto
{
       id: number;
       userName: string;
       email: string;
       token: string;
       tokenExpiration: string;
}

export interface ResourceDto
{
    id: number;
    name: string;
    capacity: number;
    category: string;
    description?: string|null;
    isActive: boolean;
}

export interface LoginRequest
{
    email: string;
    password: string;
}