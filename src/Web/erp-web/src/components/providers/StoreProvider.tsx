'use client';

import { useState, type ReactNode } from 'react';
import { Provider } from 'react-redux';
import { makeStore } from '@/lib/store/store';

export function StoreProvider({ children }: { children: ReactNode }) {
    // One store for the life of this tab
    const [store] = useState(makeStore);

    return <Provider store={store}>{children}</Provider>;
}