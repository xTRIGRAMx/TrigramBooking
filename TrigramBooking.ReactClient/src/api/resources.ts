import type {ResourceDto, ApiResponse,} from "./types";
import {request} from "./client";

export async function getResources():Promise<ApiResponse<ResourceDto[]>>
    {
        const res = await request<ResourceDto[]>("/resources","GET")
        return res;
    }