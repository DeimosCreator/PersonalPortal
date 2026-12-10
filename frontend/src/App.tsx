import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { ProfileTile } from './features/profile/ProfileTile';
import { CalendarTile } from './features/calendar-habits/CalendarTile';
import { HabitsTile } from './features/calendar-habits/HabitsTile';
import { EntertainmentTile } from './features/entertainment/EntertainmentTile';
import { NewsSection } from './features/news/NewsTile';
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

  return (
      <div className="min-h-screen bg-slate-50 text-slate-900">
        <header className="sticky top-0 z-20 border-b border-slate-200 bg-white">
          <div className="mx-auto flex max-w-7xl items-center justify-between gap-4 px-4 py-3 sm:px-6">
            <div className="flex items-baseline gap-3">
              <h1 className="text-lg font-bold tracking-tight text-slate-900">
                Личный портал
              </h1>
              <span className="hidden text-xs text-slate-400 sm:inline">
              Календарь, привычки и новости
            </span>
            </div>

            <span className="rounded-lg bg-slate-100 px-2.5 py-1 text-xs font-medium text-slate-700">
            {formatReadableDate(selectedDate)}
          </span>
          </div>
        </header>

        <main className="mx-auto max-w-7xl px-4 py-6 sm:px-6">
          <div className="grid grid-cols-1 gap-5 lg:grid-cols-12">
            <div className="space-y-5 lg:col-span-5 xl:col-span-4">
              <ProfileTile />
              <CalendarTile />
              <HabitsTile />
            </div>

            <div className="space-y-5 lg:col-span-7 xl:col-span-8">
              <EntertainmentTile />
              <NewsSection />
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