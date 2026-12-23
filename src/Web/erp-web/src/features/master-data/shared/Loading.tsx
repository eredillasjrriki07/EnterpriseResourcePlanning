import { toApiError } from '@/lib/api/errors';
import { Alert } from '@/components/ui/Alert';
import { Spinner } from '@/components/ui/Spinner';

export function Loading() {
    return (
        <div className="flex justify-center py-16 text-brand-700">
            <Spinner className="h-7 w-7" />
        </div>
    );
}

export function LoadError({ what, error, onRetry }: { what: string; error: unknown; onRetry: () => void }) {
    return (
        <Alert
            tone="error"
            title={`${what} could not be loaded.`}
            action={
                <button type="button" onClick={onRetry} className="font-semibold underline">
                    Try again
                </button>
            }
        >
            {toApiError(error).title}
        </Alert>
    );
}
