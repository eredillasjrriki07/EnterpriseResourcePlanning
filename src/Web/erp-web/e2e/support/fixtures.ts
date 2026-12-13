import { expect, test as base } from '@playwright/test';
import { AdminApi } from './api';

// "admin" is a signed-in API client of the administrator, for arranging data
export const test = base.extend<{ admin: AdminApi }>({
    // eslint-disable-next-line no-empty-pattern
    admin: async ({ }, use) => {
        const admin = await AdminApi.signIn();

        await use(admin);
        await admin.dispose();
    },
});

export { expect };