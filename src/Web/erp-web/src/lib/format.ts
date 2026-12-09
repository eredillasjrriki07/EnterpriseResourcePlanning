// "Amara Santos" becomes "AS", and "Marco Dela Cruz" becomes "MD". One word gives its first two letters.
export function initials(name: string | null | undefined): string {
  const words = (name ?? '').trim().split(/\s+/).filter(Boolean);

  if (words.length === 0) return '';
  if (words.length === 1) return words[0].slice(0, 2).toUpperCase();

  return (words[0][0] + words[1][0]).toUpperCase();
}

export function firstName(name: string): string {
  return name.trim().split(/\s+/)[0] ?? name;
}

export function greeting(date: Date): string {
  const hour = date.getHours();

  if (hour < 12) return 'Good morning';
  if (hour < 18) return 'Good afternoon';
  return 'Good evening';
}

// "Wednesday, 2 December"
export function longDate(date: Date): string {
  const weekday = date.toLocaleDateString('en-GB', { weekday: 'long' });
  const rest = date.toLocaleDateString('en-GB', { day: 'numeric', month: 'long' });

  return `${weekday}, ${rest}`;
}

function sameDay(a: Date, b: Date): boolean {
  return (
    a.getFullYear() === b.getFullYear() &&
    a.getMonth() === b.getMonth() &&
    a.getDate() === b.getDate()
  );
}

// "9 Dec 2026"
export function formatDate(iso: string | null | undefined, empty = '—'): string {
  if (!iso) return empty;

  return new Date(iso).toLocaleDateString('en-GB', { day: 'numeric', month: 'short', year: 'numeric' });
}

// "Today, 09:12" or "30 Nov 2026, 14:20". The API sends UTC, and this shows the browser's local time.
export function formatDateTime(iso: string | null | undefined, empty = 'Never'): string {
  if (!iso) return empty;

  const date = new Date(iso);
  const time = date.toLocaleTimeString('en-GB', { hour: '2-digit', minute: '2-digit' });
  const day = sameDay(date, new Date()) ? 'Today' : formatDate(iso);

  return `${day}, ${time}`;
}