import Link from 'next/link';
import { toApiError } from '@/lib/api/errors';
import { PlaceholderPanel } from '@/components/ui/PlaceholderPanel';
import { LoadError } from './Loading';

interface RecordMissingProps {
    what: string; // "partner"
    back: { label: string; href: string };
    error: unknown;
    onRetry: () => void;
}

// Shown in place of a record that does not exist or could not be loaded
export function RecordMissing({ what, back, error, onRetry }: RecordMissingProps) {
    const { status } = toApiError(error);

    // 400: the id in the address is not an id at all
    if (status !== 404 && status !== 400) {
        return <LoadError what={`The ${what}`} error={error} onRetry={onRetry} />;
    }

    return (
        <PlaceholderPanel title={`${what.charAt(0).toUpperCase()}${what.slice(1)} not found`}>
            <Link href={back.href} className="font-medium text-brand-700 hover:underline">
                Back to {back.label.toLowerCase()}
            </Link>
        </PlaceholderPanel>
    );
}
