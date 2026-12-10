import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '../../shared/api/client';
import { usePortalStore } from '../../shared/store/portalStore';

export interface TarotDraw {
    cardId: string;
    arcanaNumber: string;
    cardName: string;
    isReversed: boolean;
    meaning: string;
    advice: string;
    drawCount: number;
    drawnAt: string;
}

export interface DiceRoll {
    id: number;
    sides: number;
    value: number;
    interpretation: string;
    rolledAt: string;
}

export interface DiceSummary {
    rollCount: number;
    maxRollsPerDay: number;
    lastRoll: DiceRoll | null;
    history: DiceRoll[];
}

export interface DailyEntertainmentResponse {
    date: string;
    isEntertainment: boolean;
    disclaimer: string;
    hasBirthDate: boolean;
    zodiacName: string | null;
    zodiacSymbol: string | null;
    affirmation: string;
    focusTag: string;
    horoscopeText: string;
    luckyNumber: number;
    tarot: TarotDraw | null;
    tarotDrawsRemaining: number;
    maxTarotDrawsPerDay: number;
    tarotRuleDescription: string;
    dice: DiceSummary;
    diceRuleDescription: string;
}

export function useDailyEntertainmentQuery(date: string) {
    const profileId = usePortalStore((s) => s.profileId);

    return useQuery({
        queryKey: ['entertainment', profileId, date],
        queryFn: async () => {
            const { data } = await apiClient.get<DailyEntertainmentResponse>(
                '/api/entertainment/daily',
                { params: { date } },
            );
            return data;
        },
    });
}

export function useDrawTarotMutation() {
    const queryClient = useQueryClient();
    const profileId = usePortalStore((s) => s.profileId);

    return useMutation({
        mutationFn: async (date: string) => {
            const { data } = await apiClient.post<{
                tarot: TarotDraw;
                tarotDrawsRemaining: number;
            }>('/api/entertainment/tarot/draw', { date });
            return data;
        },
        onSuccess: (_data, date) => {
            void queryClient.invalidateQueries({ queryKey: ['entertainment', profileId, date] });
        },
    });
}

export function useRollDiceMutation() {
    const queryClient = useQueryClient();
    const profileId = usePortalStore((s) => s.profileId);

    return useMutation({
        mutationFn: async (payload: { date: string; sides: number }) => {
            const { data } = await apiClient.post<{ roll: DiceRoll; dice: DiceSummary }>(
                '/api/entertainment/dice/roll',
                payload,
            );
            return data;
        },
        onSuccess: (_data, vars) => {
            void queryClient.invalidateQueries({ queryKey: ['entertainment', profileId, vars.date] });
        },
    });
}