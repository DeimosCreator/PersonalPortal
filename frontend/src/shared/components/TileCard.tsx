import React from 'react';
import { AlertCircle, RefreshCw } from 'lucide-react';

interface TileCardProps {
    title: string;
    subtitle?: string;
    icon?: React.ReactNode;
    badge?: React.ReactNode;
    headerAction?: React.ReactNode;
    isLoading?: boolean;
    error?: string | null;
    onRetry?: () => void;
    children: React.ReactNode;
    className?: string;
}

export function TileCard({
                             title,
                             subtitle,
                             icon,
                             badge,
                             headerAction,
                             isLoading,
                             error,
                             onRetry,
                             children,
                             className = '',
                         }: TileCardProps) {
    return (
        <section
            className={`rounded-2xl border border-slate-200 bg-white p-5 shadow-xs transition-shadow hover:shadow-sm ${className}`}
        >
            <header className="mb-4 flex flex-wrap items-start justify-between gap-3">
                <div className="flex items-start gap-3">
                    {icon ? (
                        <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-xl bg-emerald-50 text-emerald-600">
                            {icon}
                        </div>
                    ) : null}
                    <div>
                        <div className="flex flex-wrap items-center gap-2">
                            <h2 className="text-base font-bold text-slate-900">{title}</h2>
                            {badge}
                        </div>
                        {subtitle ? <p className="mt-0.5 text-xs text-slate-500">{subtitle}</p> : null}
                    </div>
                </div>
                {headerAction ? <div className="shrink-0">{headerAction}</div> : null}
            </header>

            {error ? (
                <div className="flex flex-col gap-3 rounded-xl border border-red-200 bg-red-50 p-4 text-sm text-red-700">
                    <div className="flex items-start gap-2">
                        <AlertCircle className="mt-0.5 h-4 w-4 shrink-0" />
                        <span>{error}</span>
                    </div>
                    {onRetry ? (
                        <button
                            type="button"
                            onClick={onRetry}
                            className="inline-flex w-fit items-center gap-1.5 rounded-lg bg-white px-3 py-1.5 text-xs font-semibold text-red-700 shadow-xs ring-1 ring-red-200 hover:bg-red-100"
                        >
                            <RefreshCw className="h-3.5 w-3.5" />
                            Повторить
                        </button>
                    ) : null}
                </div>
            ) : isLoading ? (
                <div className="space-y-3 py-2">
                    <div className="h-4 w-3/4 animate-pulse rounded bg-slate-100" />
                    <div className="h-4 w-1/2 animate-pulse rounded bg-slate-100" />
                    <div className="h-20 w-full animate-pulse rounded-xl bg-slate-100" />
                </div>
            ) : (
                children
            )}
        </section>
    );
}