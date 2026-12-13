import { expect, test } from './support/fixtures';
import { waitForLinks } from './support/mailpit';

test('forgot password: the newest link works once, and an older one is refused at once', async ({ page, admin }) => {
    const user = await admin.createActiveUser({ name: 'Forgetful Fay' });

    // Ask for two links
    for (let attempt = 0; attempt < 2; attempt++) {
        await page.goto('/forgot-password');
        await page.getByLabel('Email').fill(user.email);
        await page.getByRole('button', { name: 'Send reset link' }).click();
        await expect(page.getByRole('heading', { name: 'Check your email' })).toBeVisible();
    }

    const [newest, older] = await waitForLinks(user.email, 'reset-password', 2);

    // The older link is refused as soon as the page opens, without any password field
    await page.goto(older);
    await expect(page.getByRole('heading', { name: 'This link is no longer valid' })).toBeVisible();
    await expect(page.getByLabel('New password')).toHaveCount(0);

    // The newest one works
    await page.goto(newest);
    await expect(page.getByRole('heading', { name: 'Choose a new password' })).toBeVisible();

    const newPassword = 'a brand new passphrase 77';

    await page.getByLabel('New password').fill(newPassword);
    await page.getByLabel('Confirm password').fill(newPassword);
    await page.getByRole('button', { name: 'Reset password' }).click();
    await expect(page.getByRole('heading', { name: 'Your password was changed' })).toBeVisible();

    // It was used up
    await page.goto(newest);
    await expect(page.getByRole('heading', { name: 'This link is no longer valid' })).toBeVisible();

    // The new password signs in
    await page.goto('/login');
    await page.getByLabel('Email').fill(user.email);
    await page.getByLabel('Password', { exact: true }).fill(newPassword);
    await page.getByRole('button', { name: 'Sign in' }).click();
    await expect(page.getByRole('heading', { name: /Good (morning|afternoon|evening), Forgetful/ })).toBeVisible();
});