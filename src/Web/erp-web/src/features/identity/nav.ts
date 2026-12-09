import { FileText, KeyRound, Shield, Users } from 'lucide-react';
import type { NavItem } from '@/components/layout/ModuleSidebar';
import { Permissions } from '@/lib/permissions';

export const identityNav: NavItem[] = [
    { href: '/identity/users', label: 'Users', icon: Users, permission: Permissions.UsersView },
    { href: '/identity/roles', label: 'Roles', icon: Shield, permission: Permissions.RolesView },
    {
        href: '/identity/permissions',
        label: 'Permissions',
        icon: KeyRound,
        permission: Permissions.PermissionsView,
    },
    { href: '/identity/audit-log', label: 'Audit log', icon: FileText, permission: Permissions.AuditView },
];