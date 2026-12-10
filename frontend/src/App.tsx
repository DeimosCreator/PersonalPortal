import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { Calendar, Newspaper, Sparkles } from 'lucide-react';
import { ProfileTile } from './features/profile/ProfileTile';
import { CalendarTile } from './features/calendar-habits/CalendarTile';
import { HabitsTile } from './features/calendar-habits/HabitsTile';
import { usePortalStore } from './shared/store/portalStore';
import { formatReadableDate } from './shared/utils/date';

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      retry: 1,
      refetchOnWindowFocus: false,
    },
  },
});

function PortalDashboard() {
  const selectedDate = usePortalStore((s) => s.selectedDate);
  const profileId = usePortalStore((s) => s.profileId);

  return (
      <div className="min-h-screen bg-slate-50 text-slate-900">
        <header className="sticky top-0 z-20 border-b border-slate-200 bg-white/90 backdrop-blur-md">
          <div className="mx-auto flex max-w-7xl flex-wrap items-center justify-between gap-3 px-4 py-3 sm:px-6">
            <div className="flex items-center gap-2.5">
              <div className="flex h-9 w-9 items-center justify-center rounded-xl bg-emerald-600 text-white shadow-xs">
                <Newspaper className="h-5 w-5" />
              </div>
              <div>
                <h1 className="text-lg font-bold tracking-tight text-slate-900">PersonalPortal</h1>
                <p className="text-xs text-slate-500">Персональный кабинет • календарь, привычки и новости</p>
              </div>
            </div>

            <div className="flex flex-wrap items-center gap-2 text-xs">
            <span className="inline-flex items-center gap-1.5 rounded-full bg-emerald-50 px-3 py-1.5 font-semibold text-emerald-700 ring-1 ring-emerald-200">
              <Calendar className="h-3.5 w-3.5" />
              {formatReadableDate(selectedDate)}
            </span>
              <span
                  title="Локальный идентификатор профиля (сохраняется в браузере)"
                  className="rounded-full bg-slate-100 px-2.5 py-1.5 font-mono text-[11px] text-slate-600"
              >
              ID: {profileId}
            </span>
            </div>
          </div>
        </header>

        <main className="mx-auto max-w-7xl px-4 py-6 sm:px-6">
          <div className="grid grid-cols-1 gap-5 lg:grid-cols-12">
            {/* Левая колонка: Профиль, Календарь, Привычки */}
            <div className="space-y-5 lg:col-span-5 xl:col-span-4">
              <ProfileTile />
              <CalendarTile />
              <HabitsTile />
            </div>

            {/* Правая колонка: Развлечения дня и Новостной портал (добавим на Шаге 6) */}
            <div className="space-y-5 lg:col-span-7 xl:col-span-8">
              <div className="rounded-2xl border border-dashed border-slate-300 bg-white/60 p-8 text-center">
                <Sparkles className="mx-auto h-8 w-8 text-slate-400" />
                <p className="mt-2 text-sm font-semibold text-slate-700">
                  Плитки развлечений и новостей подключим на Шаге 6
                </p>
              </div>
            </div>
          </div>
        </main>
      </div>
  );
}

export default function App() {
  return (
      <QueryClientProvider client={queryClient}>
        <PortalDashboard />
      </QueryClientProvider>
  );
}