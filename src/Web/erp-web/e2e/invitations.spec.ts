import { E2E_PASSWORD, uniqueEmail } from './support/data';
import { env } from './support/env';
import { expect, test } from './support/fixtures';
import { waitForLinks } from './support/mailpit';
import { signInAs } from './support/session';

test('an administrator invites someone, who activates the account from the emailed link', async ({
    page,
    context,
}) => {
    const email = uniqueEmail('invitee');

    // The administrator uses the screens
    await signInAs(context, env.adminEmail, env.adminPassword);
    await page.goto('/identity/users/new');
    await page.getByLabel('Display name').fill('Ivy Invitee');
    await page.getByLabel('Email').fill(email);
    await page.getByRole('button', { name: 'Send invitation' }).click();

    await expect(page).toHaveURL(/\/identity\/users\/[0-9a-f-]{36}/);
    await expect(page.getByText(/Invitation sent\./)).toBeVisible();
    await expect(page.getByRole('heading', { name: 'Ivy Invitee' })).toBeVisible();

    const [link] = await waitForLinks(email, 'accept-invitation');

    await page.getByRole('button', { name: 'Sign out', exact: true }).click();
    await expect(page).toHaveURL(/\/login/);

    // The invited person opens the link
    await page.goto(link);
    await expect(page.getByRole('heading', { name: 'Welcome. Set your password.' })).toBeVisible();
    await expect(page.getByLabel('Email')).toHaveValue(email);
    await expect(page.getByLabel('Email')).not.toBeEditable();

    await page.getByLabel('New password').fill(E2E_PASSWORD);
    await page.getByLabel('Confirm password').fill(E2E_PASSWORD);
    await page.getByRole('button', { name: 'Set password and activate' }).click();
    await expect(page.getByRole('heading', { name: 'Your account is active' })).toBeVisible();

    // The link was used up
    await page.goto(link);
    await expect(page.getByRole('heading', { name: 'This invitation link is no longer valid' })).toBeVisible();

    // And the new password signs in
    await page.goto('/login');
    await page.getByLabel('Email').fill(email);
    await page.getByLabel('Password', { exact: true }).fill(E2E_PASSWORD);
    await page.getByRole('button', { name: 'Sign in' }).click();
    await expect(page.getByRole('heading', { name: /Good (morning|afternoon|evening), Ivy/ })).toBeVisible();
});

test('resending an invitation replaces the previous link', async ({ page, context, admin }) => {
    const email = uniqueEmail('resend');
    const userId = await admin.inviteUser(email, 'Rex Resend', []);
    const [first] = await waitForLinks(email, 'accept-invitation');

    await signInAs(context, env.adminEmail, env.adminPassword);
    await page.goto(`/identity/users/${userId}`);
    await page.getByRole('button', { name: 'Resend invitation' }).click();
    await expect(page.getByText(/A new invitation was sent/)).toBeVisible();

    const [newest] = await waitForLinks(email, 'accept-invitation', 2);

    await page.goto(first);
    await expect(page.getByRole('heading', { name: 'This invitation link is no longer valid' })).toBeVisible();

    await page.goto(newest);
    await expect(page.getByRole('heading', { name: 'Welcome. Set your password.' })).toBeVisible();
});