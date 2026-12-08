import { request } from "./client";
import type { ApiResponse, BookingDto } from "./types";

export async function getBookings(): Promise<ApiResponse<BookingDto[]>> {
    const res = await request<BookingDto[]>("/bookings", "GET")
    return res;
}