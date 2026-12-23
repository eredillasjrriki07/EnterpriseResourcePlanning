import { Box, Database, Shield, ShoppingCart, TrendingUp, type LucideIcon } from 'lucide-react';

export interface ModuleDefinition {
  id: string;
  name: string; // the full name, on the home page and in the sidebar
  railLabel: string; // the short label under the icon in the rail
  description: string;
  href: string;
  icon: LucideIcon;
  status: 'installed' | 'planned';
  // An installed module is shown only to people who hold at least one permission starting with this
  permissionPrefix?: string;
}

// In the order they appear in the rail
export const modules: ModuleDefinition[] = [
  {
    id: 'procurement',
    name: 'Procurement',
    railLabel: 'Procurement',
    description: 'Purchasing and suppliers.',
    href: '/procurement',
    icon: ShoppingCart,
    status: 'planned',
  },
  {
    id: 'sales',
    name: 'Sales',
    railLabel: 'Sales',
    description: 'Orders and invoices.',
    href: '/sales',
    icon: TrendingUp,
    status: 'planned',
  },
  {
    id: 'inventory',
    name: 'Inventory',
    railLabel: 'Inventory',
    description: 'Stock and warehouses.',
    href: '/inventory',
    icon: Box,
    status: 'planned',
  },
  {
    id: 'master-data',
    name: 'Master Data',
    railLabel: 'Master Data',
    description: 'Partners, items, categories and units.',
    href: '/master-data',
    icon: Database,
    status: 'installed',
    permissionPrefix: 'master-data.',
  },
  {
    id: 'identity',
    name: 'Identity & Access',
    railLabel: 'Identity',
    description: 'Users, roles, permissions and the audit log.',
    href: '/identity',
    icon: Shield,
    status: 'installed',
    permissionPrefix: 'identity.',
  },
];

// Planned modules are always listed. Installed ones only when the person has access to them.
export function visibleModules(permissions: readonly string[]): ModuleDefinition[] {
  return modules.filter(
    (module) =>
      module.status === 'planned' ||
      (module.permissionPrefix !== undefined &&
        permissions.some((permission) => permission.startsWith(module.permissionPrefix!))),
  );
}