import { useState } from 'react';
import { Dices, Layers, RefreshCw, Sun } from 'lucide-react';
import { TileCard } from '../../shared/components/TileCard';
import { extractApiError } from '../../shared/api/client';
import { usePortalStore } from '../../shared/store/portalStore';
import { formatReadableDate } from '../../shared/utils/date';
import {
    useDailyEntertainmentQuery,
    useDrawTarotMutation,
    useRollDiceMutation,
} from './entertainmentApi';

const DICE_SIDES = [4, 6, 8, 10, 12, 20];

export function EntertainmentTile() {
    const selectedDate = usePortalStore((s) => s.selectedDate);
    const { data, isLoading, error, refetch } = useDailyEntertainmentQuery(selectedDate);
    const drawTarot = useDrawTarotMutation();
    const rollDice = useRollDiceMutation();

    const [sides, setSides] = useState(6);
    const [actionError, setActionError] = useState<string | null>(null);

    const handleDrawTarot = async () => {
        setActionError(null);
        try {
            await drawTarot.mutateAsync(selectedDate);
        } catch (err) {
            setActionError(extractApiError(err));
        }
    };

    const handleRollDice = async () => {
        setActionError(null);
        try {
            await rollDice.mutateAsync({ date: selectedDate, sides });
        } catch (err) {
            setActionError(extractApiError(err));
        }
    };

    return (
        <TileCard
            title="Развлечения и настрой дня"
            subtitle={`На ${formatReadableDate(selectedDate)}`}
            icon={<Sun className="h-5 w-5" />}
            badge={
                <span className="rounded-full bg-amber-50 px-2.5 py-0.5 text-[11px] font-semibold text-amber-800 ring-1 ring-amber-200">
          Развлекательный раздел
        </span>
            }
            isLoading={isLoading}
            error={error ? extractApiError(error) : null}
            onRetry={() => void refetch()}
        >
            {data ? (
                <div className="space-y-4">
                    <p className="rounded-xl bg-slate-50 px-3 py-2 text-xs text-slate-600">
                        {data.disclaimer}
                    </p>

                    {/* Установка дня и Гороскоп */}
                    <div className="grid grid-cols-1 gap-3 md:grid-cols-2">
                        <div className="rounded-xl border border-slate-200 p-3.5">
                            <div className="mb-1.5 flex items-center justify-between text-xs">
                                <span className="font-semibold text-slate-500">Установка дня</span>
                                <span className="rounded bg-slate-100 px-2 py-0.5 font-medium text-slate-700">
                  {data.focusTag}
                </span>
                            </div>
                            <p className="text-sm font-medium leading-relaxed text-slate-900">
                                «{data.affirmation}»
                            </p>
                            <p className="mt-2 text-[11px] text-slate-400">
                                Число дня (для развлечения): {data.luckyNumber}
                            </p>
                        </div>

                        <div className="rounded-xl border border-slate-200 p-3.5">
                            <div className="mb-1.5 flex items-center justify-between text-xs">
                                <span className="font-semibold text-slate-500">Гороскоп дня</span>
                                {data.hasBirthDate && data.zodiacName ? (
                                    <span className="font-semibold text-slate-800">
                    {data.zodiacSymbol} {data.zodiacName}
                  </span>
                                ) : (
                                    <span className="text-amber-700">Укажите дату рождения</span>
                                )}
                            </div>
                            <p className="text-xs leading-relaxed text-slate-700">{data.horoscopeText}</p>
                        </div>
                    </div>

                    {actionError ? (
                        <p className="rounded-xl border border-red-200 bg-red-50 px-3 py-2 text-xs text-red-700">
                            {actionError}
                        </p>
                    ) : null}

                    {/* Карта Таро и Кубик */}
                    <div className="grid grid-cols-1 gap-3 md:grid-cols-2">
                        {/* Таро */}
                        <div className="flex flex-col justify-between rounded-xl border border-slate-200 p-3.5">
                            <div>
                                <div className="mb-2 flex items-center justify-between">
                  <span className="inline-flex items-center gap-1.5 text-xs font-semibold text-slate-700">
                    <Layers className="h-4 w-4 text-slate-500" />
                    Карта Таро дня
                  </span>
                                    <span className="text-[11px] text-slate-500">
                    Попыток осталось: {data.tarotDrawsRemaining} / {data.maxTarotDrawsPerDay}
                  </span>
                                </div>

                                {data.tarot ? (
                                    <div className="rounded-xl bg-slate-50 p-3">
                                        <div className="flex items-center justify-between gap-2">
                                            <p className="text-sm font-bold text-slate-900">
                                                {data.tarot.arcanaNumber}. {data.tarot.cardName}
                                            </p>
                                            <span
                                                className={`rounded px-1.5 py-0.5 text-[10px] font-semibold ${
                                                    data.tarot.isReversed
                                                        ? 'bg-amber-100 text-amber-800'
                                                        : 'bg-emerald-100 text-emerald-800'
                                                }`}
                                            >
                        {data.tarot.isReversed ? 'Перевёрнутая' : 'Прямая'}
                      </span>
                                        </div>
                                        <p className="mt-1.5 text-xs text-slate-700">{data.tarot.meaning}</p>
                                        <p className="mt-1.5 text-[11px] text-slate-500">
                                            Совет: {data.tarot.advice}
                                        </p>
                                    </div>
                                ) : (
                                    <div className="rounded-xl border border-dashed border-slate-200 py-5 text-center text-xs text-slate-500">
                                        Карта появится после нажатия кнопки
                                    </div>
                                )}
                            </div>

                            <div className="mt-3 space-y-1.5">
                                <button
                                    type="button"
                                    onClick={() => void handleDrawTarot()}
                                    disabled={drawTarot.isPending || data.tarotDrawsRemaining <= 0}
                                    className="inline-flex w-full items-center justify-center gap-1.5 rounded-xl bg-slate-900 px-3 py-2 text-xs font-semibold text-white hover:bg-slate-800 disabled:cursor-not-allowed disabled:bg-slate-200 disabled:text-slate-500"
                                >
                                    <RefreshCw className={`h-3.5 w-3.5 ${drawTarot.isPending ? 'animate-spin' : ''}`} />
                                    {data.tarotDrawsRemaining <= 0
                                        ? 'Лимит на этот день исчерпан'
                                        : data.tarot
                                            ? 'Вытянуть уточняющую карту'
                                            : 'Вытянуть карту дня'}
                                </button>
                                <p className="text-[11px] text-slate-400">{data.tarotRuleDescription}</p>
                            </div>
                        </div>

                        {/* Виртуальный кубик */}
                        <div className="flex flex-col justify-between rounded-xl border border-slate-200 p-3.5">
                            <div>
                                <div className="mb-2 flex items-center justify-between">
                  <span className="inline-flex items-center gap-1.5 text-xs font-semibold text-slate-700">
                    <Dices className="h-4 w-4 text-slate-500" />
                    Виртуальный кубик
                  </span>
                                    <span className="text-[11px] text-slate-500">
                    Бросков: {data.dice.rollCount} / {data.dice.maxRollsPerDay}
                  </span>
                                </div>

                                {data.dice.lastRoll ? (
                                    <div className="rounded-xl bg-slate-50 p-3">
                                        <div className="flex items-center gap-3">
                                            <div className="flex h-12 w-12 shrink-0 items-center justify-center rounded-xl border border-slate-200 bg-white text-xl font-extrabold text-slate-900">
                                                {data.dice.lastRoll.value}
                                            </div>
                                            <div className="min-w-0">
                                                <p className="text-xs font-semibold text-slate-800">
                                                    Кубик D{data.dice.lastRoll.sides}
                                                </p>
                                                <p className="mt-0.5 text-xs text-slate-600">
                                                    {data.dice.lastRoll.interpretation}
                                                </p>
                                            </div>
                                        </div>

                                        {data.dice.history.length > 1 ? (
                                            <div className="mt-2.5 flex flex-wrap items-center gap-1 border-t border-slate-200/70 pt-2">
                                                <span className="text-[11px] text-slate-500">История дня:</span>
                                                {data.dice.history.map((item) => (
                                                    <span
                                                        key={item.id}
                                                        className="rounded bg-white px-1.5 py-0.5 text-[11px] font-medium text-slate-700 ring-1 ring-slate-200"
                                                    >
                            {item.value}
                                                        <span className="text-[9px] text-slate-400">/d{item.sides}</span>
                          </span>
                                                ))}
                                            </div>
                                        ) : null}
                                    </div>
                                ) : (
                                    <div className="rounded-xl border border-dashed border-slate-200 py-5 text-center text-xs text-slate-500">
                                        Результат появится после броска
                                    </div>
                                )}
                            </div>

                            <div className="mt-3 space-y-1.5">
                                <div className="flex gap-2">
                                    <select
                                        value={sides}
                                        onChange={(e) => setSides(Number(e.target.value))}
                                        className="rounded-xl border border-slate-200 bg-white px-2.5 py-2 text-xs font-semibold text-slate-700 outline-none"
                                    >
                                        {DICE_SIDES.map((s) => (
                                            <option key={s} value={s}>
                                                D{s}
                                            </option>
                                        ))}
                                    </select>
                                    <button
                                        type="button"
                                        onClick={() => void handleRollDice()}
                                        disabled={
                                            rollDice.isPending || data.dice.rollCount >= data.dice.maxRollsPerDay
                                        }
                                        className="flex-1 rounded-xl bg-emerald-600 px-3 py-2 text-xs font-semibold text-white hover:bg-emerald-700 disabled:cursor-not-allowed disabled:bg-slate-200 disabled:text-slate-500"
                                    >
                                        {data.dice.rollCount >= data.dice.maxRollsPerDay
                                            ? 'Дневной лимит бросков достигнут'
                                            : rollDice.isPending
                                                ? 'Бросаем...'
                                                : 'Бросить кубик'}
                                    </button>
                                </div>
                                <p className="text-[11px] text-slate-400">{data.diceRuleDescription}</p>
                            </div>
                        </div>
                    </div>
                </div>
            ) : null}
        </TileCard>
    );
}