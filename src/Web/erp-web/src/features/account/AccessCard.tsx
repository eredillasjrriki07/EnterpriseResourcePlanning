import type { Me } from '@/lib/api/types';
import { Badge } from '@/components/ui/Badge';
import { Panel } from '@/components/ui/Panel';

export function AccessCard({ me }: { me: Me }) {
    // A role can be assigned in more than one scope, but it is listed once here
    const roles = [...new Set(me.roles.map((role) => role.roleName))];
    const permissions = [...me.permissions].sort();

    return (
        <Panel title="Your access">
            <h3 className="text-sm font-semibold text-ink-900">Roles</h3>

            <div className="mt-2 flex flex-wrap gap-2">
                {roles.length > 0 ? (
                    roles.map((role) => (
                        <Badge key={role} tone="blue">
                            {role}
                        </Badge>
                    ))
                ) : (
                    <span className="text-sm text-slate-500">No roles</span>
                )}
            </div>

            <h3 className="mt-6 text-sm font-semibold text-ink-900">Effective permissions</h3>

            <div className="mt-2 flex flex-wrap gap-2">
                {permissions.length > 0 ? (
                    permissions.map((code) => (
                        <span key={code} className="rounded-md bg-slate-100 px-2 py-1 font-mono text-xs text-teal-800">
                            {code}
                        </span>
                    ))
                ) : (
                    <span className="text-sm text-slate-500">None</span>
                )}
            </div>
        </Panel>
    );
}