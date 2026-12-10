import { useEffect, useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { Check, Edit3, Plus, Sparkles, User } from 'lucide-react';
import { TileCard } from '../../shared/components/TileCard';
import { extractApiError } from '../../shared/api/client';
import { formatDateOnly } from '../../shared/utils/date';
import { useProfileQuery, useUpdateProfileMutation } from './profileApi';

const profileSchema = z.object({
    displayName: z.string().trim().min(1, 'Введите имя').max(80, 'Максимум 80 символов'),
    birthDate: z
        .string()
        .min(1, 'Укажите дату рождения')
        .refine((val) => val <= formatDateOnly(new Date()), 'Дата рождения не может быть в будущем')
        .refine((val) => {
            const year = Number(val.split('-')[0]);
            const currentYear = new Date().getFullYear();
            return currentYear - year <= 120;
        }, 'Возраст не может превышать 120 лет'),
});

type ProfileFormValues = z.infer<typeof profileSchema>;

export function ProfileTile() {
    const { data: profile, isLoading, error, refetch } = useProfileQuery();
    const updateMutation = useUpdateProfileMutation();

    const [isEditing, setIsEditing] = useState(false);
    const [selectedInterests, setSelectedInterests] = useState<string[]>([]);
    const [customInterest, setCustomInterest] = useState('');

    const {
        register,
        handleSubmit,
        reset,
        formState: { errors },
    } = useForm<ProfileFormValues>({
        resolver: zodResolver(profileSchema),
        defaultValues: {
            displayName: '',
            birthDate: '',
        },
    });

    useEffect(() => {
        if (profile) {
            reset({
                displayName: profile.displayName || 'Гость',
                birthDate: profile.birthDate ?? '1999-04-15',
            });
            setSelectedInterests(profile.interests);
            if (!profile.isConfigured) {
                setIsEditing(true);
            }
        }
    }, [profile, reset]);

    const toggleInterest = (interest: string) => {
        setSelectedInterests((prev) =>
            prev.some((i) => i.toLowerCase() === interest.toLowerCase())
                ? prev.filter((i) => i.toLowerCase() !== interest.toLowerCase())
                : [...prev, interest],
        );
    };

    const addCustomInterest = () => {
        const trimmed = customInterest.trim();
        if (!trimmed) return;
        if (!selectedInterests.some((i) => i.toLowerCase() === trimmed.toLowerCase())) {
            setSelectedInterests((prev) => [...prev, trimmed]);
        }
        setCustomInterest('');
    };

    const onSubmit = async (values: ProfileFormValues) => {
        await updateMutation.mutateAsync({
            displayName: values.displayName,
            birthDate: values.birthDate,
            interests: selectedInterests,
        });
        setIsEditing(false);
    };

    const allTags = Array.from(
        new Set([...(profile?.availableInterests ?? []), ...selectedInterests]),
    );

    return (
        <TileCard
            title="Профиль и интересы"
            subtitle={
                profile?.isConfigured
                    ? 'Влияет на возраст, гороскоп и подбор новостей'
                    : 'Заполните дату рождения и выберите интересы'
            }
            icon={<User className="h-5 w-5" />}
            isLoading={isLoading}
            error={error ? extractApiError(error) : null}
            onRetry={() => void refetch()}
            headerAction={
                profile?.isConfigured && !isEditing ? (
                    <button
                        type="button"
                        onClick={() => setIsEditing(true)}
                        className="inline-flex items-center gap-1.5 rounded-lg border border-slate-200 px-2.5 py-1.5 text-xs font-medium text-slate-700 hover:bg-slate-50"
                    >
                        <Edit3 className="h-3.5 w-3.5" />
                        Настроить
                    </button>
                ) : null
            }
        >
            {profile && !isEditing && profile.isConfigured ? (
                <div className="space-y-4">
                    <div className="flex flex-wrap items-center justify-between gap-3 rounded-xl bg-slate-50 p-3.5">
                        <div>
                            <p className="text-base font-bold text-slate-900">{profile.displayName}</p>
                            <p className="text-xs text-slate-500">
                                Дата рождения: {profile.birthDate} • Возраст: <span className="font-semibold text-slate-700">{profile.age}</span>
                            </p>
                        </div>
                        <div className="flex items-center gap-2 rounded-xl bg-emerald-50 px-3 py-2 text-emerald-800 ring-1 ring-emerald-200">
                            <span className="text-xl leading-none">{profile.zodiacSymbol}</span>
                            <div className="text-xs">
                                <p className="font-bold">{profile.zodiacName}</p>
                                <p className="text-emerald-700">{profile.zodiacElement}</p>
                            </div>
                        </div>
                    </div>

                    <div>
                        <p className="mb-2 text-xs font-semibold uppercase tracking-wide text-slate-500">
                            Выбранные интересы ({profile.interests.length})
                        </p>
                        {profile.interests.length > 0 ? (
                            <div className="flex flex-wrap gap-1.5">
                                {profile.interests.map((interest) => (
                                    <span
                                        key={interest}
                                        className="inline-flex items-center gap-1 rounded-full bg-emerald-50 px-2.5 py-1 text-xs font-medium text-emerald-700 ring-1 ring-emerald-200"
                                    >
                    <Sparkles className="h-3 w-3" />
                                        {interest}
                  </span>
                                ))}
                            </div>
                        ) : (
                            <p className="text-xs text-slate-500">
                                Интересы не выбраны — новости показываются в общем порядке.
                            </p>
                        )}
                    </div>
                </div>
            ) : (
                <form onSubmit={(e) => void handleSubmit(onSubmit)(e)} className="space-y-4">
                    <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
                        <div>
                            <label className="mb-1 block text-xs font-semibold text-slate-700">Имя</label>
                            <input
                                {...register('displayName')}
                                placeholder="Ваше имя"
                                className="w-full rounded-xl border border-slate-200 px-3 py-2 text-sm outline-none focus:border-emerald-500 focus:ring-2 focus:ring-emerald-100"
                            />
                            {errors.displayName ? (
                                <p className="mt-1 text-xs text-red-600">{errors.displayName.message}</p>
                            ) : null}
                        </div>

                        <div>
                            <label className="mb-1 block text-xs font-semibold text-slate-700">Дата рождения</label>
                            <input
                                type="date"
                                {...register('birthDate')}
                                className="w-full rounded-xl border border-slate-200 px-3 py-2 text-sm outline-none focus:border-emerald-500 focus:ring-2 focus:ring-emerald-100"
                            />
                            {errors.birthDate ? (
                                <p className="mt-1 text-xs text-red-600">{errors.birthDate.message}</p>
                            ) : null}
                        </div>
                    </div>

                    <div>
                        <p className="mb-2 text-xs font-semibold text-slate-700">
                            Интересы для подбора новостей
                        </p>
                        <div className="flex flex-wrap gap-1.5">
                            {allTags.map((tag) => {
                                const active = selectedInterests.some(
                                    (i) => i.toLowerCase() === tag.toLowerCase(),
                                );
                                return (
                                    <button
                                        key={tag}
                                        type="button"
                                        onClick={() => toggleInterest(tag)}
                                        className={`inline-flex items-center gap-1 rounded-full px-3 py-1 text-xs font-medium transition-colors ${
                                            active
                                                ? 'bg-emerald-600 text-white'
                                                : 'bg-slate-100 text-slate-700 hover:bg-slate-200'
                                        }`}
                                    >
                                        {active ? <Check className="h-3 w-3" /> : null}
                                        {tag}
                                    </button>
                                );
                            })}
                        </div>

                        <div className="mt-2.5 flex gap-2">
                            <input
                                value={customInterest}
                                onChange={(e) => setCustomInterest(e.target.value)}
                                onKeyDown={(e) => {
                                    if (e.key === 'Enter') {
                                        e.preventDefault();
                                        addCustomInterest();
                                    }
                                }}
                                placeholder="Свой интерес (например, AI)"
                                className="flex-1 rounded-xl border border-slate-200 px-3 py-1.5 text-xs outline-none focus:border-emerald-500"
                            />
                            <button
                                type="button"
                                onClick={addCustomInterest}
                                className="inline-flex items-center gap-1 rounded-xl bg-slate-100 px-3 py-1.5 text-xs font-medium text-slate-700 hover:bg-slate-200"
                            >
                                <Plus className="h-3.5 w-3.5" />
                                Добавить
                            </button>
                        </div>
                    </div>

                    {updateMutation.isError ? (
                        <p className="text-xs text-red-600">{extractApiError(updateMutation.error)}</p>
                    ) : null}

                    <div className="flex items-center gap-2">
                        <button
                            type="submit"
                            disabled={updateMutation.isPending}
                            className="rounded-xl bg-emerald-600 px-4 py-2 text-sm font-semibold text-white hover:bg-emerald-700 disabled:opacity-60"
                        >
                            {updateMutation.isPending ? 'Сохранение...' : 'Сохранить профиль'}
                        </button>
                        {profile?.isConfigured ? (
                            <button
                                type="button"
                                onClick={() => setIsEditing(false)}
                                className="rounded-xl border border-slate-200 px-3 py-2 text-sm font-medium text-slate-600 hover:bg-slate-50"
                            >
                                Отмена
                            </button>
                        ) : null}
                    </div>
                </form>
            )}
        </TileCard>
    );
}