import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { Check, Edit3, Plus, User } from 'lucide-react';
import { TileCard } from '../../shared/components/TileCard';
import { extractApiError } from '../../shared/api/client';
import { formatDateOnly } from '../../shared/utils/date';
import {
    type ProfileResponse,
    useProfileQuery,
    useUpdateProfileMutation,
} from './profileApi';

function isoToRuDate(iso: string | null | undefined): string {
    if (!iso || !/^\d{4}-\d{2}-\d{2}$/.test(iso)) return '';
    const [y, m, d] = iso.split('-');
    return `${d}.${m}.${y}`;
}

function parseRuDateToIso(ru: string): string | null {
    const match = /^(\d{2})\.(\d{2})\.(\d{4})$/.exec(ru.trim());
    if (!match) return null;

    const day = Number(match[1]);
    const month = Number(match[2]);
    const year = Number(match[3]);

    if (month < 1 || month > 12 || day < 1 || day > 31) return null;

    const check = new Date(year, month - 1, day);
    if (
        check.getFullYear() !== year ||
        check.getMonth() !== month - 1 ||
        check.getDate() !== day
    ) {
        return null;
    }

    return `${year}-${String(month).padStart(2, '0')}-${String(day).padStart(2, '0')}`;
}

function maskRuDate(raw: string): string {
    const digits = raw.replace(/\D/g, '').slice(0, 8);
    if (digits.length <= 2) return digits;
    if (digits.length <= 4) return `${digits.slice(0, 2)}.${digits.slice(2)}`;
    return `${digits.slice(0, 2)}.${digits.slice(2, 4)}.${digits.slice(4)}`;
}

const profileSchema = z.object({
    displayName: z.string().trim().min(1, 'Введите имя').max(80, 'Максимум 80 символов'),
    birthDateRu: z
        .string()
        .trim()
        .refine((val) => parseRuDateToIso(val) !== null, 'Введите дату в формате ДД.ММ.ГГГГ')
        .refine((val) => {
            const iso = parseRuDateToIso(val);
            return iso !== null && iso <= formatDateOnly(new Date());
        }, 'Дата рождения не может быть в будущем')
        .refine((val) => {
            const iso = parseRuDateToIso(val);
            if (!iso) return false;
            const year = Number(iso.split('-')[0]);
            return new Date().getFullYear() - year <= 120;
        }, 'Возраст не может превышать 120 лет'),
});

type ProfileFormValues = z.infer<typeof profileSchema>;

interface ProfileEditFormProps {
    profile: ProfileResponse;
    onSaved: () => void;
    onCancel?: () => void;
}

function ProfileEditForm({ profile, onSaved, onCancel }: ProfileEditFormProps) {
    const updateMutation = useUpdateProfileMutation();
    const [selectedInterests, setSelectedInterests] = useState<string[]>(profile.interests);
    const [customInterest, setCustomInterest] = useState('');

    const {
        register,
        handleSubmit,
        setValue,
        formState: { errors },
    } = useForm<ProfileFormValues>({
        resolver: zodResolver(profileSchema),
        defaultValues: {
            displayName: profile.displayName || 'Гость',
            birthDateRu: isoToRuDate(profile.birthDate) || '15.04.1999',
        },
    });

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
        const iso = parseRuDateToIso(values.birthDateRu);
        if (!iso) return;

        await updateMutation.mutateAsync({
            displayName: values.displayName,
            birthDate: iso,
            interests: selectedInterests,
        });
        onSaved();
    };

    const allTags = Array.from(
        new Set([...profile.availableInterests, ...selectedInterests]),
    );

    const birthField = register('birthDateRu');

    return (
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
                    <label className="mb-1 block text-xs font-semibold text-slate-700">
                        Дата рождения
                    </label>
                    <input
                        {...birthField}
                        type="text"
                        inputMode="numeric"
                        maxLength={10}
                        placeholder="15.04.1999"
                        onChange={(e) => {
                            const masked = maskRuDate(e.target.value);
                            setValue('birthDateRu', masked, { shouldValidate: false });
                        }}
                        className="w-full rounded-xl border border-slate-200 px-3 py-2 text-sm outline-none focus:border-emerald-500 focus:ring-2 focus:ring-emerald-100"
                    />
                    {errors.birthDateRu ? (
                        <p className="mt-1 text-xs text-red-600">{errors.birthDateRu.message}</p>
                    ) : null}
                </div>
            </div>

            <div>
                <p className="mb-2 text-xs font-semibold text-slate-700">Интересы</p>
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
                    {updateMutation.isPending ? 'Сохранение...' : 'Сохранить'}
                </button>
                {onCancel ? (
                    <button
                        type="button"
                        onClick={onCancel}
                        className="rounded-xl border border-slate-200 px-3 py-2 text-sm font-medium text-slate-600 hover:bg-slate-50"
                    >
                        Отмена
                    </button>
                ) : null}
            </div>
        </form>
    );
}

export function ProfileTile() {
    const { data: profile, isLoading, error, refetch } = useProfileQuery();
    const [editingOverride, setEditingOverride] = useState<boolean | null>(null);

    const isEditing = editingOverride ?? (profile ? !profile.isConfigured : false);

    return (
        <TileCard
            title="Профиль"
            subtitle={
                profile?.isConfigured
                    ? 'Дата рождения и интересы для ленты'
                    : 'Укажите дату рождения и интересы'
            }
            icon={<User className="h-5 w-5" />}
            isLoading={isLoading}
            error={error ? extractApiError(error) : null}
            onRetry={() => void refetch()}
            headerAction={
                profile?.isConfigured && !isEditing ? (
                    <button
                        type="button"
                        onClick={() => setEditingOverride(true)}
                        className="inline-flex items-center gap-1.5 rounded-lg border border-slate-200 px-2.5 py-1.5 text-xs font-medium text-slate-700 hover:bg-slate-50"
                    >
                        <Edit3 className="h-3.5 w-3.5" />
                        Изменить
                    </button>
                ) : null
            }
        >
            {profile && !isEditing && profile.isConfigured ? (
                <div className="space-y-3.5">
                    <div className="flex flex-wrap items-center justify-between gap-3 rounded-xl bg-slate-50 p-3.5">
                        <div>
                            <p className="text-base font-bold text-slate-900">{profile.displayName}</p>
                            <p className="text-xs text-slate-500">
                                {isoToRuDate(profile.birthDate)} ({profile.age} лет)
                            </p>
                        </div>
                        <div className="flex items-center gap-2 rounded-xl border border-slate-200 bg-white px-3 py-1.5">
                            <span className="text-lg leading-none">{profile.zodiacSymbol}</span>
                            <div className="text-xs">
                                <p className="font-semibold text-slate-800">{profile.zodiacName}</p>
                                <p className="text-slate-500">{profile.zodiacElement}</p>
                            </div>
                        </div>
                    </div>

                    <div>
                        <p className="mb-2 text-xs font-medium text-slate-500">
                            Интересы ({profile.interests.length})
                        </p>
                        {profile.interests.length > 0 ? (
                            <div className="flex flex-wrap gap-1.5">
                                {profile.interests.map((interest) => (
                                    <span
                                        key={interest}
                                        className="rounded-full bg-slate-100 px-2.5 py-1 text-xs font-medium text-slate-700"
                                    >
                    {interest}
                  </span>
                                ))}
                            </div>
                        ) : (
                            <p className="text-xs text-slate-500">
                                Интересы не выбраны — лента формируется в общем порядке.
                            </p>
                        )}
                    </div>
                </div>
            ) : profile ? (
                <ProfileEditForm
                    key={`${profile.profileKey}-${profile.birthDate ?? 'empty'}`}
                    profile={profile}
                    onSaved={() => setEditingOverride(false)}
                    onCancel={profile.isConfigured ? () => setEditingOverride(false) : undefined}
                />
            ) : null}
        </TileCard>
    );
}