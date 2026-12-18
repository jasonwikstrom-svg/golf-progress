import { getToken, clearToken } from './auth.js';

const BASE_URL = import.meta.env.VITE_API_URL;

export async function api(path, { method = 'GET', body } = {}) {
    const headers = { 'Content-Type': 'application/json' };
    const token = getToken();
    if (token) headers.Authorization = `Bearer ${token}`;
    
    const response = await fetch(`${BASE_URL}${path}`, {
        method,
        headers,
        body: body ? JSON.stringify(body) : undefined,
    });
    
    // If the response is unauthorized, clear the token
    if (response.status === 401 && token) {
        clearToken();
        window.location.href = '/login';
        return null;
    }
    
    const data = await response.json().catch(() => null);
    
    if (!response.ok) {
        throw new Error(data?.message ?? data?.title ?? 'Request failed (${response.status})');
    }
    
    return data;
}