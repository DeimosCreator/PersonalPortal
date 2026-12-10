import axios, { isAxiosError } from 'axios';
import { usePortalStore } from '../store/portalStore';

const API_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5150';

export const apiClient = axios.create({
    baseURL: API_URL,
    timeout: 15000,
    headers: {
        'Content-Type': 'application/json',
    },
});

apiClient.interceptors.request.use((config) => {
    const profileId = usePortalStore.getState().profileId;
    if (profileId) {
        config.headers['X-Profile-Id'] = profileId;
    }
    return config;
});

export function extractApiError(error: unknown): string {
    if (isAxiosError(error)) {
        const data = error.response?.data as { message?: string; title?: string } | string | undefined;
        if (typeof data === 'string' && data.trim()) return data;
        if (data && typeof data === 'object') {
            if (data.message) return data.message;
            if (data.title) return data.title;
        }
        if (!error.response) {
            return 'Нет связи с сервером. Убедитесь, что backend запущен на http://localhost:5150.';
        }
    }
    if (error instanceof Error) return error.message;
    return 'Произошла непредвиденная ошибка.';
}