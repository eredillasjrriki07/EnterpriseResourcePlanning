import { describe, expect, it } from 'vitest';
import { describeUserAgent } from './userAgent';

const cases: [string, string | null, string][] = [
    [
        'Chrome on a Mac',
        'Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36',
        'Chrome on macOS',
    ],
    [
        'Edge on Windows',
        'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36 Edg/120.0.0.0',
        'Edge on Windows',
    ],
    [
        'Safari on an iPhone (its text also says "Mac OS X")',
        'Mozilla/5.0 (iPhone; CPU iPhone OS 17_1 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.1 Mobile/15E148 Safari/604.1',
        'Safari on iPhone',
    ],
    [
        'Firefox on Linux',
        'Mozilla/5.0 (X11; Linux x86_64; rv:121.0) Gecko/20100101 Firefox/121.0',
        'Firefox on Linux',
    ],
    [
        'Chrome on Android (its text also says "Linux")',
        'Mozilla/5.0 (Linux; Android 14; Pixel 8) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Mobile Safari/537.36',
        'Chrome on Android',
    ],
    ['a tool that is not a browser', 'PostmanRuntime/7.36.0', 'PostmanRuntime'],
    ['nothing at all', null, 'Unknown device'],
];

describe('describeUserAgent', () => {
    it.each(cases)('%s', (_label, userAgent, expected) => {
        expect(describeUserAgent(userAgent)).toBe(expected);
    });
});