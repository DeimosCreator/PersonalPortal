import { RotateCcw, SlidersHorizontal } from 'lucide-react';
import { TileCard } from '../../shared/components/TileCard';
import type { AdaptationSnapshot, WeightEntry } from './newsApi';

interface AdaptationPanelProps {
    adaptation?: AdaptationSnapshot;
    isLoading: boolean;
    isResetting: boolean;
    onReset: () => void;
}

function WeightChips({ title, items }: { title: string; items: WeightEntry[] }) {
    return (
        <div>
            <p className="mb-1.5 text-[11px] font-semibold uppercase tracking-wide text-slate-500">
                {title}
            </p>
            {items.length === 0 ? (
                <p className="text-xs text-slate-400">Пока нет сдвигов (используются базовые веса)</p>
            ) : (
                <div className="flex flex-wrap gap-1.5">
                    {items.map((entry) => (
                        <span
                            key={entry.key}
                            className={`rounded-lg px-2 py-1 text-xs font-medium ${
                                entry.weight > 0
                                    ? 'bg-emerald-50 text-emerald-800 ring-1 ring-emerald-200'
                                    : 'bg-rose-50 text-rose-800 ring-1 ring-rose-200'
                            }`}
                        >
              {entry.key}: {entry.weight > 0 ? `+${entry.weight}` : entry.weight}
            </span>
                    ))}
                </div>
            )}
        </div>
    );
}

export function AdaptationPanel({
                                    adaptation,
                                    isLoading,
                                    isResetting,
                                    onReset,
                                }: AdaptationPanelProps) {
    const hasChanges =
        (adaptation?.positiveFeedbackCount ?? 0) > 0 ||
        (adaptation?.negativeFeedbackCount ?? 0) > 0;

    return (
        <TileCard
            title="Параметры адаптации ленты"
            subtitle="Как профиль и ваши оценки влияют на порядок новостей"
            icon={<SlidersHorizontal className="h-5 w-5" />}
            isLoading={isLoading}
            headerAction={
                <button
                    type="button"
                    onClick={onReset}
                    disabled={isResetting || !hasChanges}
                    className="inline-flex items-center gap-1.5 rounded-lg border border-slate-200 px-2.5 py-1.5 text-xs font-medium text-slate-700 hover:bg-slate-50 disabled:cursor-not-allowed disabled:opacity-50"
                >
                    <RotateCcw className={`h-3.5 w-3.5 ${isResetting ? 'animate-spin' : ''}`} />
                    Сбросить адаптацию
                </button>
            }
        >
            {adaptation ? (
                <div className="space-y-4">
                    {/* Базовые факторы */}
                    <div className="grid grid-cols-3 gap-2 rounded-xl bg-slate-50 p-3 text-center text-xs">
                        <div>
                            <p className="text-slate-500">Интерес профиля</p>
                            <p className="mt-0.5 font-bold text-slate-900">+{adaptation.baseInterestWeight}</p>
                        </div>
                        <div>
                            <p className="text-slate-500">Свежесть (до)</p>
                            <p className="mt-0.5 font-bold text-slate-900">+{adaptation.baseRecencyWeight}</p>
                        </div>
                        <div>
                            <p className="text-slate-500">Возраст профиля</p>
                            <p className="mt-0.5 font-bold text-slate-900">
                                +{adaptation.baseProfileAffinityWeight}
                            </p>
                        </div>
                    </div>

                    <div className="flex flex-wrap items-center gap-3 text-xs text-slate-600">
            <span>
              Оценок «Интересно»:{' '}
                <strong className="text-emerald-700">{adaptation.positiveFeedbackCount}</strong>
            </span>
                        <span>•</span>
                        <span>
              Оценок «Не интересно»:{' '}
                            <strong className="text-rose-700">{adaptation.negativeFeedbackCount}</strong>
            </span>
                    </div>

                    <div className="grid grid-cols-1 gap-3 md:grid-cols-2">
                        <WeightChips title="Сдвиг весов по темам" items={adaptation.categoryWeights} />
                        <WeightChips title="Сдвиг весов по источникам" items={adaptation.sourceWeights} />
                    </div>

                    <WeightChips
                        title="Ключевые слова из оценённых новостей"
                        items={adaptation.topKeywordWeights}
                    />

                    {adaptation.recentSignals.length > 0 ? (
                        <div className="border-t border-slate-100 pt-3">
                            <p className="mb-1.5 text-[11px] font-semibold uppercase tracking-wide text-slate-500">
                                Последние сигналы адаптации
                            </p>
                            <ul className="space-y-1">
                                {adaptation.recentSignals.slice(0, 5).map((sig) => (
                                    <li
                                        key={`${sig.articleId}-${sig.createdAt}`}
                                        className="flex items-center justify-between gap-2 text-xs text-slate-600"
                                    >
                    <span className="truncate">
                      <span
                          className={`mr-1.5 font-semibold ${
                              sig.reaction === 'Interesting' ? 'text-emerald-700' : 'text-rose-700'
                          }`}
                      >
                        {sig.reaction === 'Interesting' ? '+ Интересно' : '− Не интересно'}
                      </span>
                        {sig.title}
                    </span>
                                        <span className="shrink-0 text-[11px] text-slate-400">{sig.category}</span>
                                    </li>
                                ))}
                            </ul>
                        </div>
                    ) : null}
                </div>
            ) : null}
        </TileCard>
    );
}