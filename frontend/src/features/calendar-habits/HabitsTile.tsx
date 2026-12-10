import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { Check, CheckSquare, Flame, History, Plus, Trash2 } from 'lucide-react';
import { TileCard } from '../../shared/components/TileCard';
import { extractApiError } from '../../shared/api/client';
import { usePortalStore } from '../../shared/store/portalStore';
import { formatReadableDate } from '../../shared/utils/date';
import {
    useCreateHabitMutation,
    useDeleteHabitMutation,
    useHabitsForDateQuery,
    useToggleHabitMutation,
} from './habitsApi';

const COLORS = ['#10B981', '#3B82F6', '#8B5CF6', '#F59E0B', '#EC4899'];
const CATEGORIES = ['Здоровье', 'Продуктивность', 'Спорт', 'Обучение', 'Режим'];

const createHabitSchema = z.object({
    title: z.string().trim().min(1, 'Введите название').max(120, 'Максимум 120 символов'),
    category: z.string(),
});

type CreateHabitForm = z.infer<typeof createHabitSchema>;

export function HabitsTile() {
    const selectedDate = usePortalStore((s) => s.selectedDate);
    const { data, isLoading, error, refetch } = useHabitsForDateQuery(selectedDate);
    const createMutation = useCreateHabitMutation();
    const toggleMutation = useToggleHabitMutation();
    const deleteMutation = useDeleteHabitMutation();

    const [selectedColor, setSelectedColor] = useState(COLORS[0]);
    const [showHistory, setShowHistory] = useState(false);
    const [toggleError, setToggleError] = useState<string | null>(null);

    const {
        register,
        handleSubmit,
        reset,
        formState: { errors },
    } = useForm<CreateHabitForm>({
        resolver: zodResolver(createHabitSchema),
        defaultValues: { title: '', category: CATEGORIES[0] },
    });

    const onCreate = async (values: CreateHabitForm) => {
        setToggleError(null);
        await createMutation.mutateAsync({
            title: values.title,
            category: values.category,
            color: selectedColor,
        });
        reset({ title: '', category: values.category });
    };

    const onToggle = async (habitId: number) => {
        setToggleError(null);
        try {
            await toggleMutation.mutateAsync({ habitId, date: selectedDate });
        } catch (err) {
            setToggleError(extractApiError(err));
        }
    };

    return (
        <TileCard
            title="Привычки дня"
            subtitle={`Отметки на ${formatReadableDate(selectedDate)}`}
            icon={<CheckSquare className="h-5 w-5" />}
            badge={
                data ? (
                    <span className="rounded-full bg-slate-100 px-2 py-0.5 text-xs font-semibold text-slate-700">
            {data.completedCount} / {data.totalCount}
          </span>
                ) : null
            }
            headerAction={
                <button
                    type="button"
                    onClick={() => setShowHistory((prev) => !prev)}
                    className={`inline-flex items-center gap-1 rounded-lg border px-2.5 py-1 text-xs font-medium ${
                        showHistory
                            ? 'border-emerald-300 bg-emerald-50 text-emerald-700'
                            : 'border-slate-200 text-slate-700 hover:bg-slate-50'
                    }`}
                >
                    <History className="h-3.5 w-3.5" />
                    История
                </button>
            }
            isLoading={isLoading}
            error={error ? extractApiError(error) : null}
            onRetry={() => void refetch()}
        >
            <div className="space-y-4">
                <form onSubmit={(e) => void handleSubmit(onCreate)(e)} className="space-y-2.5 rounded-xl bg-slate-50 p-3">
                    <div className="flex gap-2">
                        <input
                            {...register('title')}
                            placeholder="Новая привычка (например, 15 мин чтения)"
                            className="flex-1 rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm outline-none focus:border-emerald-500"
                        />
                        <button
                            type="submit"
                            disabled={createMutation.isPending}
                            className="inline-flex items-center gap-1 rounded-xl bg-emerald-600 px-3 py-2 text-sm font-semibold text-white hover:bg-emerald-700 disabled:opacity-60"
                        >
                            <Plus className="h-4 w-4" />
                            <span className="hidden sm:inline">Добавить</span>
                        </button>
                    </div>
                    {errors.title ? <p className="text-xs text-red-600">{errors.title.message}</p> : null}

                    <div className="flex flex-wrap items-center justify-between gap-2">
                        <select
                            {...register('category')}
                            className="rounded-lg border border-slate-200 bg-white px-2.5 py-1 text-xs text-slate-700 outline-none"
                        >
                            {CATEGORIES.map((cat) => (
                                <option key={cat} value={cat}>
                                    {cat}
                                </option>
                            ))}
                        </select>

                        <div className="flex items-center gap-1.5">
                            {COLORS.map((color) => (
                                <button
                                    key={color}
                                    type="button"
                                    onClick={() => setSelectedColor(color)}
                                    aria-label={`Цвет ${color}`}
                                    style={{ backgroundColor: color }}
                                    className={`h-5 w-5 rounded-full transition-transform ${
                                        selectedColor === color ? 'scale-110 ring-2 ring-slate-400 ring-offset-1' : 'opacity-70'
                                    }`}
                                />
                            ))}
                        </div>
                    </div>
                </form>

                {toggleError ? (
                    <p className="rounded-xl border border-red-200 bg-red-50 px-3 py-2 text-xs text-red-700">
                        {toggleError}
                    </p>
                ) : null}

                {data && data.habits.length === 0 ? (
                    <div className="rounded-xl border border-dashed border-slate-200 py-8 text-center">
                        <p className="text-sm font-medium text-slate-600">Пока нет ни одной привычки</p>
                        <p className="mt-1 text-xs text-slate-400">Добавьте первую привычку выше и отмечайте прогресс по дням</p>
                    </div>
                ) : (
                    <ul className="space-y-2">
                        {data?.habits.map((habit) => (
                            <li
                                key={habit.id}
                                className={`flex items-center justify-between gap-3 rounded-xl border p-3 transition-colors ${
                                    habit.isCompletedOnSelectedDate
                                        ? 'border-emerald-200 bg-emerald-50/50'
                                        : 'border-slate-200 bg-white hover:bg-slate-50'
                                }`}
                            >
                                <button
                                    type="button"
                                    onClick={() => void onToggle(habit.id)}
                                    disabled={toggleMutation.isPending}
                                    className="flex flex-1 items-center gap-3 text-left"
                                >
                  <span
                      style={{
                          borderColor: habit.isCompletedOnSelectedDate ? habit.color : '#CBD5E1',
                          backgroundColor: habit.isCompletedOnSelectedDate ? habit.color : 'transparent',
                      }}
                      className="flex h-6 w-6 shrink-0 items-center justify-center rounded-lg border-2 transition-colors"
                  >
                    {habit.isCompletedOnSelectedDate ? <Check className="h-3.5 w-3.5 text-white" /> : null}
                  </span>

                                    <div className="min-w-0 flex-1">
                                        <p
                                            className={`truncate text-sm font-semibold ${
                                                habit.isCompletedOnSelectedDate ? 'text-slate-500 line-through' : 'text-slate-900'
                                            }`}
                                        >
                                            {habit.title}
                                        </p>
                                        <div className="mt-0.5 flex flex-wrap items-center gap-2 text-[11px] text-slate-500">
                                            <span>{habit.category}</span>
                                            <span>•</span>
                                            <span className="inline-flex items-center gap-0.5 font-medium text-amber-600">
                        <Flame className="h-3 w-3" /> серия: {habit.currentStreak}
                      </span>
                                            <span>•</span>
                                            <span>всего: {habit.totalCompletions}</span>
                                        </div>
                                    </div>
                                </button>

                                <button
                                    type="button"
                                    onClick={() => void deleteMutation.mutateAsync(habit.id)}
                                    disabled={deleteMutation.isPending}
                                    title="Удалить привычку"
                                    className="rounded-lg p-1.5 text-slate-400 hover:bg-red-50 hover:text-red-600"
                                >
                                    <Trash2 className="h-4 w-4" />
                                </button>
                            </li>
                        ))}
                    </ul>
                )}

                {showHistory && data ? (
                    <div className="border-t border-slate-100 pt-3">
                        <h3 className="mb-2 text-xs font-semibold uppercase tracking-wide text-slate-500">
                            Последние отметки ({data.recentHistory.length})
                        </h3>
                        {data.recentHistory.length === 0 ? (
                            <p className="text-xs text-slate-400">История отметок пока пуста.</p>
                        ) : (
                            <ul className="max-h-44 space-y-1.5 overflow-y-auto pr-1">
                                {data.recentHistory.map((entry, idx) => (
                                    <li
                                        key={`${entry.habitId}-${entry.completedDate}-${idx}`}
                                        className="flex items-center justify-between rounded-lg bg-slate-50 px-2.5 py-1.5 text-xs"
                                    >
                    <span className="flex items-center gap-2 truncate font-medium text-slate-700">
                      <span
                          style={{ backgroundColor: entry.color }}
                          className="h-2 w-2 shrink-0 rounded-full"
                      />
                        {entry.habitTitle}
                    </span>
                                        <span className="shrink-0 text-slate-500">{entry.completedDate}</span>
                                    </li>
                                ))}
                            </ul>
                        )}
                    </div>
                ) : null}
            </div>
        </TileCard>
    );
}