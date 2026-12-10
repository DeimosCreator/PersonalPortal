import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '../../shared/api/client';
import { usePortalStore } from '../../shared/store/portalStore';

export interface ProfileResponse {
    profileKey: string;
    displayName: string;
    birthDate: string | null;
    age: number | null;
    zodiacSign: string | null;
    zodiacName: string | null;
    zodiacSymbol: string | null;
    zodiacElement: string | null;
    interests: string[];
    availableInterests: string[];
    isConfigured: boolean;
}

export interface UpdateProfilePayload {
    displayName: string;
    birthDate: string;
    interests: string[];
}

export function useProfileQuery() {
    const profileId = usePortalStore((s) => s.profileId);

    return useQuery({
        queryKey: ['profile', profileId],
        queryFn: async () => {
            const { data } = await apiClient.get<ProfileResponse>('/api/profile');
            return data;
        },
    });
}

export function useUpdateProfileMutation() {
    const queryClient = useQueryClient();
    const profileId = usePortalStore((s) => s.profileId);

    return useMutation({
        mutationFn: async (payload: UpdateProfilePayload) => {
            const { data } = await apiClient.put<ProfileResponse>('/api/profile', payload);
            return data;
        },
        onSuccess: (updated) => {
            queryClient.setQueryData(['profile', profileId], updated);
            void queryClient.invalidateQueries({ queryKey: ['news', profileId] });
            void queryClient.invalidateQueries({ queryKey: ['entertainment', profileId] });
        },
    });
}