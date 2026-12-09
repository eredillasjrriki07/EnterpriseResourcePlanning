// The "?next=" address in the login page says where to go after signing in.
// Only addresses inside this app are accepted, so a link like
// /login?next=https://evil.example can't send someone to another site.
export function safeNextPath(next: string | null): string {
  if (next && next.startsWith('/') && !next.startsWith('//') && !next.startsWith('/\\')) {
    return next;
  }

  return '/';
}