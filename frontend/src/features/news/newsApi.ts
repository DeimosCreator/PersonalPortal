import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '../../shared/api/client';
import { usePortalStore } from '../../shared/store/portalStore';

export interface ScoreFactor {
    factorKey: string;
    description: string;
    impact: number;
}

export interface ScoredNewsItem {
    articleId: string;
    title: string;
    summary: string;
    url: string;
    sourceName: string;
    category: string;
    publishedAtUtc: string;
    totalScore: number;
    selectionSummary: string;
    scoreFactors: ScoreFactor[];
    keywords: string[];
    userReaction: 'Interesting' | 'NotInteresting' | null;
}

export interface SourceStatus {
    sourceName: string;
    url: string;
    isAvailable: boolean;
    itemsLoaded: number;
    errorMessage: string | null;
}

export interface WeightEntry {
    key: string;
    weight: number;
}

export interface RecentSignal {
    articleId: string;
    title: string;
    sourceName: string;
    category: string;
    reaction: string;
    createdAt: string;
}

export interface AdaptationSnapshot {
    baseInterestWeight: number;
    baseRecencyWeight: number;
    baseProfileAffinityWeight: number;
    positiveFeedbackCount: number;
    negativeFeedbackCount: number;
    categoryWeights: WeightEntry[];
    sourceWeights: WeightEntry[];
    topKeywordWeights: WeightEntry[];
    recentSignals: RecentSignal[];
    updatedAt: string;
}

export interface NewsFeedResponse {
    items: ScoredNewsItem[];
    sources: SourceStatus[];
    hasUnavailableSources: boolean;
    allSourcesUnavailable: boolean;
    warningMessage: string | null;
    adaptation: AdaptationSnapshot;
    fetchedAtUtc: string;
}

export function useNewsQuery() {
    const profileId = usePortalStore((s) => s.profileId);

    return useQuery({
        queryKey: ['news', profileId],
        queryFn: async () => {
            const { data } = await apiClient.get<NewsFeedResponse>('/api/news');
            return data;
        },
    });
}

export function useRefreshNewsMutation() {
    const queryClient = useQueryClient();
    const profileId = usePortalStore((s) => s.profileId);

    return useMutation({
        mutationFn: async () => {
            const { data } = await apiClient.get<NewsFeedResponse>('/api/news', {
                params: { refresh: true },
            });
            return data;
        },
        onSuccess: (fresh) => {
            queryClient.setQueryData(['news', profileId], fresh);
        },
    });
}

export function useNewsFeedbackMutation() {
    const queryClient = useQueryClient();
    const profileId = usePortalStore((s) => s.profileId);

    return useMutation({
        mutationFn: async (payload: {
            item: ScoredNewsItem;
            reaction: 'Interesting' | 'NotInteresting';
        }) => {
            const { data } = await apiClient.post('/api/news/feedback', {
                articleId: payload.item.articleId,
                reaction: payload.reaction,
                title: payload.item.title,
                sourceName: payload.item.sourceName,
                category: payload.item.category,
                keywords: payload.item.keywords,
            });
            return data;
        },
        onSuccess: () => {
            void queryClient.invalidateQueries({ queryKey: ['news', profileId] });
        },
    });
}

export function useResetAdaptationMutation() {
    const queryClient = useQueryClient();
    const profileId = usePortalStore((s) => s.profileId);

    return useMutation({
        mutationFn: async () => {
            const { data } = await apiClient.post<AdaptationSnapshot>('/api/news/adaptation/reset');
            return data;
        },
        onSuccess: () => {
            void queryClient.invalidateQueries({ queryKey: ['news', profileId] });
        },
    });
}