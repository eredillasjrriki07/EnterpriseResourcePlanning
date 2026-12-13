import { env } from './support/env';
import { expect, test } from './support/fixtures';
import { signInAs } from './support/session';

test('an administrative action shows up in the audit log, with its details', async ({ page, context, admin }) => {
    const user = await admin.createActiveUser({ name: 'Audit Alma' });

    await signInAs(context, env.adminEmail, env.adminPassword);

    // Deactivate her through the screen
    await page.goto(`/identity/users/${user.id}`);
    await page.getByRole('button', { name: 'Deactivate' }).click();
    await page.getByRole('dialog').getByRole('button', { name: 'Deactivate' }).click();
    await expect(page.getByText(/The user was deactivated/)).toBeVisible();

    // Find the entry
    await page.goto('/identity/audit-log');
    await page.getByLabel('Search the audit log').fill(user.email);

    const row = page.getByRole('row').filter({ hasText: 'UserDeactivated' });

    await expect(row).toHaveCount(1);
    await row.click();

    // The detail panel names the subject, and shows the request details
    await expect(page.getByRole('heading', { name: 'Audit Alma' })).toBeVisible();
    await expect(page.getByText('Correlation id')).toBeVisible();
});