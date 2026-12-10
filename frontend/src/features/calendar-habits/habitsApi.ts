import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '../../shared/api/client';
import { usePortalStore } from '../../shared/store/portalStore';

export interface HabitItem {
    id: number;
    title: string;
    category: string;
    color: string;
    isCompletedOnSelectedDate: boolean;
    currentStreak: number;
    totalCompletions: number;
    recentCompletedDates: string[];
}

export interface HabitHistoryEntry {
    habitId: number;
    habitTitle: string;
    color: string;
    completedDate: string;
    completedAt: string;
}

export interface HabitsForDateResponse {
    selectedDate: string;
    completedCount: number;
    totalCount: number;
    habits: HabitItem[];
    recentHistory: HabitHistoryEntry[];
}

export interface CalendarDaySummary {
    date: string;
    completedCount: number;
    totalCount: number;
    completedHabitTitles: string[];
}

export interface HabitCalendarResponse {
    year: number;
    month: number;
    totalHabits: number;
    days: CalendarDaySummary[];
}

export function useHabitsForDateQuery(date: string) {
    const profileId = usePortalStore((s) => s.profileId);

    return useQuery({
        queryKey: ['habits', profileId, date],
        queryFn: async () => {
            const { data } = await apiClient.get<HabitsForDateResponse>('/api/habits', {
                params: { date },
            });
            return data;
        },
    });
}

export function useHabitCalendarQuery(year: number, month: number) {
    const profileId = usePortalStore((s) => s.profileId);

    return useQuery({
        queryKey: ['habits-calendar', profileId, year, month],
        queryFn: async () => {
            const { data } = await apiClient.get<HabitCalendarResponse>('/api/habits/calendar', {
                params: { year, month },
            });
            return data;
        },
    });
}

export function useCreateHabitMutation() {
    const queryClient = useQueryClient();
    const profileId = usePortalStore((s) => s.profileId);

    return useMutation({
        mutationFn: async (payload: { title: string; category: string; color: string }) => {
            const { data } = await apiClient.post<HabitItem>('/api/habits', payload);
            return data;
        },
        onSuccess: () => {
            void queryClient.invalidateQueries({ queryKey: ['habits', profileId] });
            void queryClient.invalidateQueries({ queryKey: ['habits-calendar', profileId] });
        },
    });
}

export function useToggleHabitMutation() {
    const queryClient = useQueryClient();
    const profileId = usePortalStore((s) => s.profileId);

    return useMutation({
        mutationFn: async (payload: { habitId: number; date: string }) => {
            const { data } = await apiClient.post<{ isCompleted: boolean; date: string }>(
                `/api/habits/${payload.habitId}/toggle`,
                { date: payload.date },
            );
            return data;
        },
        onSuccess: () => {
            void queryClient.invalidateQueries({ queryKey: ['habits', profileId] });
            void queryClient.invalidateQueries({ queryKey: ['habits-calendar', profileId] });
        },
    });
}

export function useDeleteHabitMutation() {
    const queryClient = useQueryClient();
    const profileId = usePortalStore((s) => s.profileId);

    return useMutation({
        mutationFn: async (habitId: number) => {
            await apiClient.delete(`/api/habits/${habitId}`);
        },
        onSuccess: () => {
            void queryClient.invalidateQueries({ queryKey: ['habits', profileId] });
            void queryClient.invalidateQueries({ queryKey: ['habits-calendar', profileId] });
        },
    });
}