import { create } from 'zustand';
import { formatDateOnly } from '../utils/date';

const PROFILE_STORAGE_KEY = 'personal_portal_profile_id';

function getOrCreateProfileId(): string {
    const existing = localStorage.getItem(PROFILE_STORAGE_KEY);
    if (existing && existing.trim().length > 0) {
        return existing;
    }
    const created =
        typeof crypto !== 'undefined' && typeof crypto.randomUUID === 'function'
            ? `web-${crypto.randomUUID().slice(0, 8)}`
            : `web-${Date.now()}`;
    localStorage.setItem(PROFILE_STORAGE_KEY, created);
    return created;
}

interface PortalState {
    profileId: string;
    selectedDate: string;
    calendarYear: number;
    calendarMonth: number;
    setSelectedDate: (date: string) => void;
    setCalendarMonth: (year: number, month: number) => void;
    goToToday: () => void;
}

const today = new Date();

export const usePortalStore = create<PortalState>((set) => ({
    profileId: getOrCreateProfileId(),
    selectedDate: formatDateOnly(today),
    calendarYear: today.getFullYear(),
    calendarMonth: today.getMonth() + 1,

    setSelectedDate: (date) => {
        const [y, m] = date.split('-').map(Number);
        set({
            selectedDate: date,
            calendarYear: y,
            calendarMonth: m,
        });
    },

    setCalendarMonth: (year, month) =>
        set({
            calendarYear: year,
            calendarMonth: month,
        }),

    goToToday: () => {
        const now = new Date();
        set({
            selectedDate: formatDateOnly(now),
            calendarYear: now.getFullYear(),
            calendarMonth: now.getMonth() + 1,
        });
    },
}));