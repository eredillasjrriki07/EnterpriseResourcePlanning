import { Permissions } from '../src/lib/permissions';
import { expect, test } from './support/fixtures';
import { signInAs } from './support/session';

test('a person with a few permissions sees only the pages they may use', async ({ page, context, admin }) => {
    const user = await admin.createActiveUser({
        name: 'Limited Lena',
        permissions: [Permissions.RolesView, Permissions.PermissionsView],
    });

    await signInAs(context, user.email, user.password);

    // /identity forwards to the first page she may open
    await page.goto('/identity');
    await expect(page).toHaveURL(/\/identity\/roles/);

    const sidebar = page.getByRole('navigation', { name: 'Identity & Access', exact: true });

    await expect(sidebar.getByRole('link', { name: 'Roles' })).toBeVisible();
    await expect(sidebar.getByRole('link', { name: 'Permissions' })).toBeVisible();
    await expect(sidebar.getByRole('link', { name: 'Users' })).toHaveCount(0);
    await expect(sidebar.getByRole('link', { name: 'Audit log' })).toHaveCount(0);

    // She may look at roles but not change them
    await expect(page.getByRole('button', { name: 'New role' })).toHaveCount(0);

    // A page she may not open, typed in by hand
    await page.goto('/identity/users');
    await expect(page.getByText("You don't have access to this page")).toBeVisible();
});

test('a person without any Identity permission does not see the module at all', async ({ page, context, admin }) => {
    const user = await admin.createActiveUser({ name: 'Plain Pat' });

    await signInAs(context, user.email, user.password);
    await page.goto('/');

    await expect(page.getByRole('heading', { name: /Good (morning|afternoon|evening), Plain/ })).toBeVisible();
    await expect(page.getByRole('navigation', { name: 'Modules' }).getByRole('link', { name: 'Identity' })).toHaveCount(0);
    await expect(page.getByRole('link', { name: /Identity & Access/ })).toHaveCount(0);
});