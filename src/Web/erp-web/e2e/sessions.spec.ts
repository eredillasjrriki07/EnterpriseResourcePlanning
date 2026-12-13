import { env } from './support/env';
import { expect, test } from './support/fixtures';
import { signInAs } from './support/session';

test('revoking another device signs it out', async ({ page, browser, admin }) => {
    const user = await admin.createActiveUser({ name: 'Session Sam' });

    // Device 1 is this page
    await signInAs(page.context(), user.email, user.password);

    // Device 2 is a separate browser context, with its own cookies, like another computer
    const otherContext = await browser.newContext({ baseURL: env.webUrl, ignoreHTTPSErrors: true });
    const other = await otherContext.newPage();

    await signInAs(otherContext, user.email, user.password);
    await other.goto('/account');
    await expect(other.getByRole('heading', { name: 'My account' })).toBeVisible();

    await page.goto('/account');
    await expect(page.getByText('This device')).toBeVisible();
    await expect(page.getByRole('button', { name: 'Revoke' })).toHaveCount(1);

    await page.getByRole('button', { name: 'Revoke' }).click();
    await expect(page.getByRole('button', { name: 'Revoke' })).toHaveCount(0);

    // The other device is signed out the next time it loads
    await other.reload();
    await expect(other).toHaveURL(/\/login/);

    await otherContext.close();
});