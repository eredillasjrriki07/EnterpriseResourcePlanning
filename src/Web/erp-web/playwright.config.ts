import { defineConfig, devices } from '@playwright/test';

const webUrl = process.env.E2E_WEB_URL ?? 'https://localhost:3000';

export default defineConfig({
    testDir: './e2e',
    timeout: 60_000,
    expect: { timeout: 10_000 },
    fullyParallel: false,
    workers: 1, // the tests share one database and one mailbox
    retries: 0,
    reporter: [['list'], ['html', { open: 'never' }]],
    use: {
        baseURL: webUrl,
        ignoreHTTPSErrors: true, // the development certificates are not from a public authority
        trace: 'retain-on-failure',
    },
    projects: [{ name: 'chromium', use: { ...devices['Desktop Chrome'] } }],
    webServer: {
        command: 'npm run dev',
        url: webUrl,
        ignoreHTTPSErrors: true,
        reuseExistingServer: true, // use the server that is already running
        timeout: 120_000,
    },
});