import { useState } from 'react';
import {
    AlertTriangle,
    ChevronDown,
    ChevronUp,
    ExternalLink,
    Newspaper,
    RefreshCw,
    ThumbsDown,
    ThumbsUp,
} from 'lucide-react';
import { TileCard } from '../../shared/components/TileCard';
import { extractApiError } from '../../shared/api/client';
import {
    type ScoredNewsItem,
    useNewsFeedbackMutation,
    useNewsQuery,
    useRefreshNewsMutation,
    useResetAdaptationMutation,
} from './newsApi';
import { AdaptationPanel } from './AdaptationPanel';

function formatNewsTime(iso: string): string {
    const date = new Date(iso);
    return new Intl.DateTimeFormat('ru-RU', {
        day: '2-digit',
        month: '2-digit',
        hour: '2-digit',
        minute: '2-digit',
    }).format(date);
}

export function NewsSection() {
    const { data, isLoading, error, refetch } = useNewsQuery();
    const refreshMutation = useRefreshNewsMutation();
    const feedbackMutation = useNewsFeedbackMutation();
    const resetMutation = useResetAdaptationMutation();

    const [expandedId, setExpandedId] = useState<string | null>(null);
    const [selectedCategory, setSelectedCategory] = useState<string>('Все');

    const categories = [
        'Все',
        ...Array.from(new Set(data?.items.map((i) => i.category) ?? [])),
    ];

    const visibleItems =
        selectedCategory === 'Все'
            ? (data?.items ?? [])
            : (data?.items.filter((i) => i.category === selectedCategory) ?? []);

    const handleFeedback = (
        item: ScoredNewsItem,
        reaction: 'Interesting' | 'NotInteresting',
    ) => {
        void feedbackMutation.mutateAsync({ item, reaction });
    };

    return (
        <div className="space-y-5">
            <AdaptationPanel
                adaptation={data?.adaptation}
                isLoading={isLoading}
                isResetting={resetMutation.isPending}
                onReset={() => void resetMutation.mutateAsync()}
            />

            <TileCard
                title="Персональная лента новостей"
                subtitle="Реальные RSS-источники, ранжирование по вашему профилю и оценкам"
                icon={<Newspaper className="h-5 w-5" />}
                isLoading={isLoading}
                error={error ? extractApiError(error) : null}
                onRetry={() => void refetch()}
                headerAction={
                    <button
                        type="button"
                        onClick={() => void refreshMutation.mutateAsync()}
                        disabled={refreshMutation.isPending}
                        className="inline-flex items-center gap-1.5 rounded-lg border border-slate-200 px-2.5 py-1.5 text-xs font-medium text-slate-700 hover:bg-slate-50 disabled:opacity-60"
                    >
                        <RefreshCw
                            className={`h-3.5 w-3.5 ${refreshMutation.isPending ? 'animate-spin' : ''}`}
                        />
                        Обновить ленту
                    </button>
                }
            >
                {data ? (
                    <div className="space-y-4">
                        {/* Статус источников */}
                        <div className="flex flex-wrap items-center gap-2 text-[11px]">
                            {data.sources.map((src) => (
                                <span
                                    key={src.sourceName}
                                    title={src.errorMessage ?? `Загружено: ${src.itemsLoaded}`}
                                    className={`inline-flex items-center gap-1.5 rounded-full px-2.5 py-1 font-medium ${
                                        src.isAvailable
                                            ? 'bg-slate-100 text-slate-700'
                                            : 'bg-red-50 text-red-700 ring-1 ring-red-200'
                                    }`}
                                >
                  <span
                      className={`h-1.5 w-1.5 rounded-full ${
                          src.isAvailable ? 'bg-emerald-500' : 'bg-red-500'
                      }`}
                  />
                                    {src.sourceName}
                                    {src.isAvailable ? ` (${src.itemsLoaded})` : ' — недоступен'}
                </span>
                            ))}
                        </div>

                        {data.warningMessage ? (
                            <div className="flex items-start gap-2 rounded-xl border border-amber-200 bg-amber-50 p-3 text-xs text-amber-900">
                                <AlertTriangle className="mt-0.5 h-4 w-4 shrink-0" />
                                <span>{data.warningMessage}</span>
                            </div>
                        ) : null}

                        {/* Фильтр по категориям */}
                        {data.items.length > 0 ? (
                            <div className="flex flex-wrap gap-1.5">
                                {categories.map((cat) => (
                                    <button
                                        key={cat}
                                        type="button"
                                        onClick={() => setSelectedCategory(cat)}
                                        className={`rounded-full px-3 py-1 text-xs font-medium transition-colors ${
                                            selectedCategory === cat
                                                ? 'bg-slate-900 text-white'
                                                : 'bg-slate-100 text-slate-600 hover:bg-slate-200'
                                        }`}
                                    >
                                        {cat}
                                    </button>
                                ))}
                            </div>
                        ) : null}

                        {/* Список новостей */}
                        {data.allSourcesUnavailable || visibleItems.length === 0 ? (
                            <div className="rounded-xl border border-dashed border-slate-200 py-10 text-center">
                                <p className="text-sm font-semibold text-slate-700">
                                    {data.allSourcesUnavailable
                                        ? 'Источники новостей сейчас недоступны'
                                        : 'По выбранному фильтру новостей нет'}
                                </p>
                                <p className="mt-1 text-xs text-slate-500">
                                    {data.allSourcesUnavailable
                                        ? 'Проверьте подключение к интернету и нажмите «Обновить ленту».'
                                        : 'Попробуйте выбрать категорию «Все».'}
                                </p>
                            </div>
                        ) : (
                            <div className="space-y-3">
                                {visibleItems.map((item, index) => {
                                    const isExpanded = expandedId === item.articleId;
                                    const isInteresting = item.userReaction === 'Interesting';
                                    const isNotInteresting = item.userReaction === 'NotInteresting';

                                    return (
                                        <article
                                            key={item.articleId}
                                            className={`rounded-xl border p-4 transition-colors ${
                                                isNotInteresting
                                                    ? 'border-slate-200 bg-slate-50/70 opacity-75'
                                                    : isInteresting
                                                        ? 'border-emerald-200 bg-emerald-50/30'
                                                        : 'border-slate-200 bg-white'
                                            }`}
                                        >
                                            <div className="mb-1.5 flex flex-wrap items-center justify-between gap-2 text-xs">
                                                <div className="flex flex-wrap items-center gap-2 text-slate-500">
                                                    <span className="font-semibold text-slate-700">#{index + 1}</span>
                                                    <span className="rounded bg-slate-100 px-2 py-0.5 font-medium text-slate-700">
                            {item.category}
                          </span>
                                                    <span className="font-medium text-slate-700">{item.sourceName}</span>
                                                    <span>{formatNewsTime(item.publishedAtUtc)}</span>
                                                </div>
                                                <span className="rounded-md bg-slate-100 px-2 py-0.5 font-mono text-[11px] font-semibold text-slate-700">
                          рейтинг: {item.totalScore}
                        </span>
                                            </div>

                                            <a
                                                href={item.url}
                                                target="_blank"
                                                rel="noopener noreferrer"
                                                className="group inline-flex items-start gap-1.5 text-base font-bold leading-snug text-slate-900 hover:text-emerald-700"
                                            >
                                                <span>{item.title}</span>
                                                <ExternalLink className="mt-1 h-3.5 w-3.5 shrink-0 opacity-40 group-hover:opacity-100" />
                                            </a>

                                            {item.summary ? (
                                                <p className="mt-1.5 text-xs leading-relaxed text-slate-600">
                                                    {item.summary}
                                                </p>
                                            ) : null}

                                            {/* Причина выбора */}
                                            <div className="mt-3 rounded-lg bg-slate-50 px-3 py-2 text-xs text-slate-600">
                                                <span className="font-semibold text-slate-700">Почему выбрана: </span>
                                                {item.selectionSummary}
                                            </div>

                                            <div className="mt-3 flex flex-wrap items-center justify-between gap-2">
                                                <div className="flex items-center gap-2">
                                                    <button
                                                        type="button"
                                                        onClick={() => handleFeedback(item, 'Interesting')}
                                                        disabled={feedbackMutation.isPending}
                                                        className={`inline-flex items-center gap-1.5 rounded-lg px-2.5 py-1.5 text-xs font-medium transition-colors ${
                                                            isInteresting
                                                                ? 'bg-emerald-600 text-white'
                                                                : 'border border-slate-200 bg-white text-slate-700 hover:bg-emerald-50 hover:text-emerald-700'
                                                        }`}
                                                    >
                                                        <ThumbsUp className="h-3.5 w-3.5" />
                                                        Интересно
                                                    </button>

                                                    <button
                                                        type="button"
                                                        onClick={() => handleFeedback(item, 'NotInteresting')}
                                                        disabled={feedbackMutation.isPending}
                                                        className={`inline-flex items-center gap-1.5 rounded-lg px-2.5 py-1.5 text-xs font-medium transition-colors ${
                                                            isNotInteresting
                                                                ? 'bg-rose-600 text-white'
                                                                : 'border border-slate-200 bg-white text-slate-700 hover:bg-rose-50 hover:text-rose-700'
                                                        }`}
                                                    >
                                                        <ThumbsDown className="h-3.5 w-3.5" />
                                                        Не интересно
                                                    </button>
                                                </div>

                                                {item.scoreFactors.length > 0 ? (
                                                    <button
                                                        type="button"
                                                        onClick={() =>
                                                            setExpandedId(isExpanded ? null : item.articleId)
                                                        }
                                                        className="inline-flex items-center gap-1 text-xs font-medium text-slate-500 hover:text-slate-800"
                                                    >
                                                        Детали расчёта
                                                        {isExpanded ? (
                                                            <ChevronUp className="h-3.5 w-3.5" />
                                                        ) : (
                                                            <ChevronDown className="h-3.5 w-3.5" />
                                                        )}
                                                    </button>
                                                ) : null}
                                            </div>

                                            {isExpanded ? (
                                                <ul className="mt-2.5 space-y-1 border-t border-slate-100 pt-2.5 text-xs">
                                                    {item.scoreFactors.map((factor, idx) => (
                                                        <li
                                                            key={`${factor.factorKey}-${idx}`}
                                                            className="flex items-center justify-between gap-2 text-slate-600"
                                                        >
                                                            <span>{factor.description}</span>
                                                            <span
                                                                className={`font-mono font-semibold ${
                                                                    factor.impact >= 0 ? 'text-emerald-700' : 'text-rose-700'
                                                                }`}
                                                            >
                                {factor.impact >= 0 ? `+${factor.impact}` : factor.impact}
                              </span>
                                                        </li>
                                                    ))}
                                                </ul>
                                            ) : null}
                                        </article>
                                    );
                                })}
                            </div>
                        )}
                    </div>
                ) : null}
            </TileCard>
        </div>
    );
}