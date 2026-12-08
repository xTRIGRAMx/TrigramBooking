export interface ApiResponse<T> {
    success: boolean;
    data?: T | null;
    errorMessage?: string;
    isNetworkError: boolean;
    statusCode?: number;
}

export interface AuthDto {
    id: number;
    userName: string;
    email: string;
    token: string;
    tokenExpiration: string;
}

export interface ResourceDto {
    id: number;
    name: string;
    capacity: number;
    category: string;
    description?: string | null;
    isActive: boolean;
}

export interface LoginRequest {
    email: string;
    password: string;
}

export interface BookingDto {
    id: number;
    resourceId: number;
    resourceName: string;
    userId: number;
    userName: string;
    startTimeUtc: string;
    endTimeUtc: string;
    status: number; // 0 = Confirmed, 1 = Cancelled (confirm format below)
}

export interface CreateBookingRequest {
    resourceId: number;
    startTimeUtc: string;
    endTimeUtc: string;
}

export interface CreateResourceRequest {
    name: string;
    capacity: number;
    category: string;
    description?: string | null;
    isActive: boolean;
}

export interface RegisterRequest {
    username: string;
    email: string;
    password: string;
}

export interface RescheduleBookingRequest {
    startTimeUtc: string;
    endTimeUtc: string;
}

export interface AvailableWindowDto {
    windowStartUtc: string;
    latestStartTimeUtc: string;
}

