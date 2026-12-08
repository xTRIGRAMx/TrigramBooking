import { useEffect, useState } from "react";
import type { BookingDto } from "../api/types";
import { getBookings } from "../api/bookings";


export function Bookings() {
    const [bookings, setBookings] = useState<BookingDto[]>([]);
    useEffect(() => {
        async function load() {
            const result = await getBookings();
            if (result.success && result.data != null) {
                setBookings(result.data);
            }
        }
        load();
    }, []);

    return (
        <ul>
            {bookings.map((b) => (
                <li key={b.id}>
                    <div>{b.resourceName}</div>
                    <div>{b.status === 0 ? "Confirmed" : "Cancelled"}</div>
                    <div>{b.startTimeUtc}</div>
                    <div>{b.endTimeUtc}</div>
                    <div>{b.userName}</div>
                </li>
            ))}
        </ul>
    )
} 
