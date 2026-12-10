import { CalendarDays, ChevronLeft, ChevronRight } from 'lucide-react';
import { TileCard } from '../../shared/components/TileCard';
import { extractApiError } from '../../shared/api/client';
import { usePortalStore } from '../../shared/store/portalStore';
import { formatDateOnly, formatMonthTitle, formatReadableDate } from '../../shared/utils/date';
import { useHabitCalendarQuery } from './habitsApi';

const WEEKDAYS = ['Пн', 'Вт', 'Ср', 'Чт', 'Пт', 'Сб', 'Вс'];

export function CalendarTile() {
    const selectedDate = usePortalStore((s) => s.selectedDate);
    const calendarYear = usePortalStore((s) => s.calendarYear);
    const calendarMonth = usePortalStore((s) => s.calendarMonth);
    const setSelectedDate = usePortalStore((s) => s.setSelectedDate);
    const setCalendarMonth = usePortalStore((s) => s.setCalendarMonth);
    const goToToday = usePortalStore((s) => s.goToToday);

    const { data, isLoading, error, refetch } = useHabitCalendarQuery(calendarYear, calendarMonth);

    const todayStr = formatDateOnly(new Date());
    const firstDayOfMonth = new Date(calendarYear, calendarMonth - 1, 1);
    const daysInMonth = new Date(calendarYear, calendarMonth, 0).getDate();
    const startOffset = (firstDayOfMonth.getDay() + 6) % 7; // Пн = 0 ... Вс = 6

    const summaryMap = new Map(data?.days.map((d) => [d.date, d]) ?? []);

    const prevMonth = () => {
        if (calendarMonth === 1) setCalendarMonth(calendarYear - 1, 12);
        else setCalendarMonth(calendarYear, calendarMonth - 1);
    };

    const nextMonth = () => {
        if (calendarMonth === 12) setCalendarMonth(calendarYear + 1, 1);
        else setCalendarMonth(calendarYear, calendarMonth + 1);
    };

    return (
        <TileCard
            title="Календарь"
            subtitle={`Выбран день: ${formatReadableDate(selectedDate)}`}
            icon={<CalendarDays className="h-5 w-5" />}
            isLoading={isLoading}
            error={error ? extractApiError(error) : null}
            onRetry={() => void refetch()}
            headerAction={
                <button
                    type="button"
                    onClick={goToToday}
                    className="rounded-lg border border-slate-200 px-2.5 py-1 text-xs font-medium text-slate-700 hover:bg-slate-50"
                >
                    Сегодня
                </button>
            }
        >
            <div className="space-y-3">
                <div className="flex items-center justify-between">
                    <button
                        type="button"
                        onClick={prevMonth}
                        aria-label="Предыдущий месяц"
                        className="rounded-lg p-1.5 text-slate-600 hover:bg-slate-100"
                    >
                        <ChevronLeft className="h-4 w-4" />
                    </button>
                    <span className="text-sm font-semibold text-slate-800">
            {formatMonthTitle(calendarYear, calendarMonth)}
          </span>
                    <button
                        type="button"
                        onClick={nextMonth}
                        aria-label="Следующий месяц"
                        className="rounded-lg p-1.5 text-slate-600 hover:bg-slate-100"
                    >
                        <ChevronRight className="h-4 w-4" />
                    </button>
                </div>

                <div className="grid grid-cols-7 gap-1 text-center">
                    {WEEKDAYS.map((day) => (
                        <div key={day} className="py-1 text-[11px] font-semibold text-slate-400">
                            {day}
                        </div>
                    ))}

                    {Array.from({ length: startOffset }).map((_, idx) => (
                        <div key={`empty-${idx}`} />
                    ))}

                    {Array.from({ length: daysInMonth }).map((_, idx) => {
                        const dayNum = idx + 1;
                        const dateStr = `${calendarYear}-${String(calendarMonth).padStart(2, '0')}-${String(dayNum).padStart(2, '0')}`;
                        const isSelected = dateStr === selectedDate;
                        const isToday = dateStr === todayStr;
                        const dayInfo = summaryMap.get(dateStr);
                        const hasCompletions = (dayInfo?.completedCount ?? 0) > 0;
                        const allCompleted =
                            hasCompletions &&
                            (data?.totalHabits ?? 0) > 0 &&
                            (dayInfo?.completedCount ?? 0) >= (data?.totalHabits ?? 0);

                        return (
                            <button
                                key={dateStr}
                                type="button"
                                onClick={() => setSelectedDate(dateStr)}
                                title={
                                    dayInfo
                                        ? `Выполнено: ${dayInfo.completedCount} из ${dayInfo.totalCount}`
                                        : undefined
                                }
                                className={`relative flex h-9 flex-col items-center justify-center rounded-xl text-xs font-medium transition-colors ${
                                    isSelected
                                        ? 'bg-emerald-600 font-bold text-white shadow-xs'
                                        : isToday
                                            ? 'bg-emerald-50 font-bold text-emerald-700 ring-1 ring-emerald-300'
                                            : 'text-slate-700 hover:bg-slate-100'
                                }`}
                            >
                                <span>{dayNum}</span>
                                {hasCompletions ? (
                                    <span
                                        className={`mt-0.5 h-1.5 w-1.5 rounded-full ${
                                            isSelected
                                                ? 'bg-white'
                                                : allCompleted
                                                    ? 'bg-emerald-500'
                                                    : 'bg-amber-400'
                                        }`}
                                    />
                                ) : null}
                            </button>
                        );
                    })}
                </div>

                <div className="flex items-center justify-between border-t border-slate-100 pt-2.5 text-[11px] text-slate-500">
          <span className="inline-flex items-center gap-1.5">
            <span className="h-2 w-2 rounded-full bg-emerald-500" /> Все привычки
          </span>
                    <span className="inline-flex items-center gap-1.5">
            <span className="h-2 w-2 rounded-full bg-amber-400" /> Частично
          </span>
                </div>
            </div>
        </TileCard>
    );
}