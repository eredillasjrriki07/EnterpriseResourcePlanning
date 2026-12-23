import {
    FileText,
    FileUp,
    FolderTree,
    Handshake,
    Package,
    Ruler,
    ShoppingBag,
    Tags,
    Truck,
} from 'lucide-react';
import type { NavItem } from '@/components/layout/ModuleSidebar';
import { MasterDataPermissions as P } from '@/lib/permissions';

export const masterDataNav: NavItem[] = [
    {
        href: '/master-data/business-partners',
        label: 'Business partners',
        icon: Handshake,
        permission: P.BusinessPartnersView,
    },
    { href: '/master-data/customers', label: 'Customers', icon: ShoppingBag, permission: P.CustomersView },
    { href: '/master-data/suppliers', label: 'Suppliers', icon: Truck, permission: P.SuppliersView },
    { href: '/master-data/items', label: 'Items', icon: Package, permission: P.ItemsView },
    {
        href: '/master-data/item-categories',
        label: 'Item categories',
        icon: FolderTree,
        permission: P.ItemCategoriesView,
    },
    {
        href: '/master-data/category-attributes',
        label: 'Attributes',
        icon: Tags,
        permission: P.ItemCategoriesView,
    },
    {
        href: '/master-data/units-of-measure',
        label: 'Units of measure',
        icon: Ruler,
        permission: P.UnitsOfMeasureView,
    },
    { href: '/master-data/imports', label: 'Imports', icon: FileUp, permission: P.ImportsView },
    { href: '/master-data/audit-history', label: 'Audit history', icon: FileText, permission: P.AuditView },
];
