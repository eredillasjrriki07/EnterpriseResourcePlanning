import { FreshOnVisit } from '@/components/providers/FreshOnVisit';
import { NewImportView } from '@/features/master-data/imports/NewImportView';

// No RequirePermission: it depends on what is imported, so the view checks it
export default function NewImportPage() {
    return (
        <FreshOnVisit>
            <NewImportView />
        </FreshOnVisit>
    );
}
