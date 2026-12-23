'use client';

import { usePathname, useRouter, useSearchParams } from 'next/navigation';

// Keeps the open record in the address (?id=...), so a reload shows the same one.
// Without a valid id, the first record is open.
export function useSelection<T extends { id: string }>(items: T[] | undefined) {
    const router = useRouter();
    const pathname = usePathname();
    const requested = useSearchParams().get('id');

    return {
        selected: items?.find((item) => item.id === requested) ?? items?.[0] ?? null,
        select: (id: string) => router.replace(`${pathname}?id=${id}`),
    };
}
