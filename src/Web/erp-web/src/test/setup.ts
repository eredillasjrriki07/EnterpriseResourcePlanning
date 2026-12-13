import '@testing-library/jest-dom/vitest';
import { cleanup } from '@testing-library/react';
import { afterEach } from 'vitest';

// Some tests compare dates and times as text, so they all run in the same time zone
process.env.TZ = 'UTC';

afterEach(() => {
    cleanup(); // removes what the last test rendered
});