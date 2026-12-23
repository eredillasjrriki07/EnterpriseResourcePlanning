import type { ApiError } from '@/lib/api/errors';
import { Alert } from '@/components/ui/Alert';

interface FormErrorProps {
    error: ApiError | null;
    shown?: string[]; // fields that show their own message
    onReload?: () => void;
}

export function FormError({ error, shown = [], onReload }: FormErrorProps) {
    if (!error) return null;

    if (error.code === 'masterdata.concurrency_conflict') {
        return (
            <Alert
                tone="warning"
                action={
                    onReload && (
                        <button type="button" onClick={onReload} className="font-semibold underline">
                            Reload
                        </button>
                    )
                }
            >
                Someone else changed this record while you were editing. Reload to see the latest version.
            </Alert>
        );
    }

    const fields = Object.entries(error.fieldErrors);
    const messages = fields.filter(([field]) => !shown.includes(field)).flatMap(([, texts]) => texts);

    if (fields.length > 0 && messages.length === 0) return null; // every message is already under its field

    return (
        <Alert tone="error">
            {messages.length === 0
                ? error.title
                : messages.map((message) => <p key={message}>{message}</p>)}
        </Alert>
    );
}
