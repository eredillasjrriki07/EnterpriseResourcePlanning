import type { Me } from '@/lib/api/types';
import { Panel } from '@/components/ui/Panel';
import { TextField } from '@/components/ui/TextField';

// Read-only on purpose: only a user administrator can change someone's name
export function ProfileCard({ me }: { me: Me }) {
    return (
        <Panel title="Profile">
            <div className="grid gap-5 sm:grid-cols-2">
                <TextField label="Display name" value={me.displayName} readOnly />
                <TextField label="Email" value={me.email} readOnly />
            </div>

            <p className="mt-4 text-sm text-slate-500">Ask a user administrator if your name needs to change.</p>
        </Panel>
    );
}