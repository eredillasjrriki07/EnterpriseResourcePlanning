import { env } from './support/env';
import { expect, test } from './support/fixtures';
import { signInAs } from './support/session';

test('saving a user that someone else changed shows the conflict warning', async ({ page, context, admin }) => {
    const user = await admin.createActiveUser({ name: 'Conflict Carl' });

    // Two tabs of the same administrator
    await signInAs(context, env.adminEmail, env.adminPassword);

    const first = page;
    const second = await context.newPage();

    await first.goto(`/identity/users/${user.id}`);
    await second.goto(`/identity/users/${user.id}`);
    await expect(second.getByLabel('Display name')).toHaveValue('Conflict Carl');

    // The first tab saves a change
    await first.getByLabel('Display name').fill('Carl Changed Once');
    await first.getByRole('button', { name: 'Save changes' }).click();
    await expect(first.getByRole('heading', { name: 'Carl Changed Once' })).toBeVisible();

    // The second tab still holds the old version, and its save is refused
    await second.getByLabel('Display name').fill('Carl Changed Twice');
    await second.getByRole('button', { name: 'Save changes' }).click();

    await expect(second.getByText(/Someone else changed this user/)).toBeVisible();
    await expect(second.getByLabel('Display name')).toHaveValue('Carl Changed Twice'); // what was typed stays

    // Reload shows the change of the first tab
    await second.getByRole('button', { name: 'Reload' }).click();
    await expect(second.getByLabel('Display name')).toHaveValue('Carl Changed Once');
});