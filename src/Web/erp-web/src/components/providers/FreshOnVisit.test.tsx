import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { Activity, useState } from 'react';
import { describe, expect, it } from 'vitest';
import { FreshOnVisit } from './FreshOnVisit';

function Counter() {
    const [count, setCount] = useState(0);

    return <button onClick={() => setCount((value) => value + 1)}>Count: {count}</button>;
}

describe('FreshOnVisit', () => {
    it('keeps its content while the page stays open', async () => {
        const user = userEvent.setup();

        render(
            <FreshOnVisit>
                <Counter />
            </FreshOnVisit>,
        );

        await user.click(screen.getByRole('button'));

        expect(screen.getByRole('button')).toHaveTextContent('Count: 1');
    });

    // This is what Next.js does with cacheComponents: it hides the page you leave instead of removing it
    it('starts again after the page was hidden and shown', async () => {
        const user = userEvent.setup();

        const page = (mode: 'visible' | 'hidden') => (
            <Activity mode={mode}>
                <FreshOnVisit>
                    <Counter />
                </FreshOnVisit>
            </Activity>
        );

        const { rerender } = render(page('visible'));

        await user.click(screen.getByRole('button'));
        expect(screen.getByRole('button')).toHaveTextContent('Count: 1');

        rerender(page('hidden'));
        rerender(page('visible'));

        expect(await screen.findByRole('button', { name: 'Count: 0' })).toBeInTheDocument();
    });
});