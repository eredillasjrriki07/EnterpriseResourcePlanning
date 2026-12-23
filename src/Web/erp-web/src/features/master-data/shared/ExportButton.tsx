'use client';

import { Download } from 'lucide-react';
import { toApiError } from '@/lib/api/errors';
import { useExportFileMutation, type ExportResource } from '@/lib/api/filesApi';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { useToast } from '@/lib/hooks/useToast';
import { Button } from '@/components/ui/Button';

interface ExportButtonProps {
    resource: ExportResource;
    permission: string;
    filter?: object; // the same filters as the list
}

export function ExportButton({ resource, permission, filter }: ExportButtonProps) {
    const { can } = usePermissions();
    const toast = useToast();
    const [exportFile, { isLoading }] = useExportFileMutation();

    if (!can(permission)) return null;

    async function onClick() {
        try {
            await exportFile({ resource, filter }).unwrap();
        } catch (err) {
            const error = toApiError(err);

            toast.error(Object.values(error.fieldErrors)[0]?.[0] ?? error.title);
        }
    }

    return (
        <Button variant="secondary" loading={isLoading} onClick={onClick}>
            {!isLoading && <Download className="h-4 w-4" aria-hidden="true" />}
            Export
        </Button>
    );
}
