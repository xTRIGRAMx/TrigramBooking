import { useEffect, useState } from "react";
import type { ResourceDto } from "../api/types";
import { getResources } from "../api/resources";


export function Resources() {
    const [resources, setResources] = useState<ResourceDto[]>([]);
    useEffect(() => {
        async function load() {
            const result = await getResources();
            if (result.success && result.data != null) {
                setResources(result.data);
            }
        }
        load();
    }, []);

    return (
        <ul>
            {resources.map((p) => (
                <li key={p.id}>
                    <div>{p.name}</div>
                    <div>{p.isActive ? "Active" : "Inactive"}</div>
                    <div>{p.category}</div>
                    <div>{p.capacity}</div>
                    <div>{p.description}</div>
                </li>
            ))}
        </ul>
    )
} 
