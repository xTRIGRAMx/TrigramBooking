import type {LoginRequest ,AuthDto, ApiResponse,} from "./types";
import {request,setToken } from "./client";

export async function login(lRequest: LoginRequest):Promise<ApiResponse<AuthDto>>
    {
        const res = await request<AuthDto>("/auth/login","POST",lRequest)

        if(!res.success)
        {
            return res
        }


        if (res.data != null) {
            setToken(res.data.token);
        }
        return res;
    }