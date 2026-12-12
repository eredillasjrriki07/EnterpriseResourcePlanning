'use client';

import { Fragment, useEffect, useState, type ReactNode } from 'react';

// Gives its content a fresh start every time the person leaves the page: typed text, messages and
// "sent" screens are gone when they come back. Wrap the form of any page that should start empty.
export function FreshOnVisit({ children }: { children: ReactNode }) {
    const [visit, setVisit] = useState(0);

    // The cleanup runs when the page is left, whether it is removed or only hidden
    useEffect(() => {
        return () => setVisit((count) => count + 1);
    }, []);

    return <Fragment key={visit}>{children}</Fragment>;
}