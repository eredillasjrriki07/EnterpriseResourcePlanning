import { uniqueEmail } from './support/data';
import { expect, test } from './support/fixtures';

test('a wrong sign-in shows one generic message', async ({ page }) => {
    await page.goto('/login');

    // An address that does not exist, so the administrator account never gets close to a lockout
    await page.getByLabel('Email').fill(uniqueEmail('nobody'));
    await page.getByLabel('Password', { exact: true }).fill('not-a-real-password');
    await page.getByRole('button', { name: 'Sign in' }).click();

    await expect(page.getByText('Invalid email or password.')).toBeVisible();
});

test('a signed-in person stays signed in after a reload, and can sign out', async ({ page, context, admin }) => {
    const user = await admin.createActiveUser({ name: 'Reload Rita' });
    const { signInAs } = await import('./support/session');

    await signInAs(context, user.email, user.password);
    await page.goto('/');

    const greeting = page.getByRole('heading', { name: /Good (morning|afternoon|evening), Reload/ });

    await expect(greeting).toBeVisible();

    await page.reload();
    await expect(greeting).toBeVisible(); // the silent refresh through the cookie

    await page.getByRole('button', { name: 'Sign out', exact: true }).click();
    await expect(page).toHaveURL(/\/login/);
});

test('a protected page sends a signed-out visitor to sign in, and back again', async ({ page, admin }) => {
    const user = await admin.createActiveUser({ name: 'Return Rex' });

    await page.goto('/account');
    await expect(page).toHaveURL(/\/login\?next=%2Faccount/);

    await page.getByLabel('Email').fill(user.email);
    await page.getByLabel('Password', { exact: true }).fill(user.password);
    await page.getByRole('button', { name: 'Sign in' }).click();

    await expect(page).toHaveURL(/\/account$/);
    await expect(page.getByRole('heading', { name: 'My account' })).toBeVisible();
});