import type { PermissionInfo } from './api/types';

export interface PermissionGroup {
    key: string; // for example "identity.users"
    items: PermissionInfo[];
}

// "identity.users.view" becomes "identity.users"
export function groupKey(code: string): string {
    const index = code.lastIndexOf('.');

    return index === -1 ? code : code.slice(0, index);
}

// "identity.users.view" becomes "identity"
export function moduleOf(code: string): string {
    return code.split('.')[0];
}

// "identity.users.view" becomes "View", and "identity.users.reset-mfa" becomes "Reset mfa"
export function actionLabel(code: string): string {
    const action = code.slice(code.lastIndexOf('.') + 1).replace(/-/g, ' ');

    return action.charAt(0).toUpperCase() + action.slice(1);
}

// "View" first, then the other actions in alphabetical order
function compareActions(a: PermissionInfo, b: PermissionInfo): number {
    const aIsView = a.code.endsWith('.view');
    const bIsView = b.code.endsWith('.view');

    if (aIsView !== bIsView) {
        return aIsView ? -1 : 1;
    }

    return a.code.localeCompare(b.code);
}

export function groupPermissions(permissions: PermissionInfo[]): PermissionGroup[] {
    const groups = new Map<string, PermissionInfo[]>();

    for (const permission of permissions) {
        const key = groupKey(permission.code);
        const items = groups.get(key);

        if (items) {
            items.push(permission);
        } else {
            groups.set(key, [permission]);
        }
    }

    return [...groups.entries()]
        .sort(([a], [b]) => a.localeCompare(b))
        .map(([key, items]) => ({ key, items: [...items].sort(compareActions) }));
}