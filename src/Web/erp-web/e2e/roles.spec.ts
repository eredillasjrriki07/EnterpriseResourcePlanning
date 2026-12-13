import { Permissions } from '../src/lib/permissions';
import { stamp } from './support/data';
import { env } from './support/env';
import { expect, test } from './support/fixtures';
import { signInAs } from './support/session';

function escapeRegExp(text: string): string {
    return text.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
}

test('create a role with a permission, find it saved after a reload, then delete it', async ({
    page,
    context,
    admin,
}) => {
    const name = `E2E role ${stamp()}`;
    const description = await admin.permissionDescription(Permissions.AuditView);

    await signInAs(context, env.adminEmail, env.adminPassword);
    await page.goto('/identity/roles');
    await page.getByRole('button', { name: 'New role' }).click();

    await page.getByLabel('Name', { exact: true }).fill(name);
    await page.getByLabel('Description', { exact: true }).fill('Created by the end-to-end test');

    // The checkbox is found by the description of the permission, which is unique
    const checkbox = page.getByRole('checkbox', { name: new RegExp(escapeRegExp(description)) });

    await checkbox.check();
    await page.getByRole('button', { name: 'Create role' }).click();
    await expect(page.getByText('Role created.')).toBeVisible();

    // The address now says which role is open, so a reload shows the same one
    await page.reload();
    await expect(page.getByRole('heading', { name })).toBeVisible();
    await expect(checkbox).toBeChecked();

    // Delete it
    await page.getByRole('button', { name: 'Delete role' }).click();
    await page.getByRole('dialog').getByRole('button', { name: 'Delete role' }).click();
    await expect(page.getByText('Role deleted.')).toBeVisible();
    await expect(page.getByRole('list', { name: 'Roles' }).getByText(name)).toHaveCount(0);
});