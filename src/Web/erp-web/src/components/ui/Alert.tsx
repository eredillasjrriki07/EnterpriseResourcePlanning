import { CircleAlert, CircleCheck, Info, TriangleAlert, type LucideIcon } from 'lucide-react';
import type { ReactNode } from 'react';

type Tone = 'error' | 'warning' | 'info' | 'success';

const tones: Record<Tone, { box: string; Icon: LucideIcon }> = {
    error: { box: 'bg-red-100 text-red-900', Icon: CircleAlert },
    warning: { box: 'bg-amber-100 text-amber-900', Icon: TriangleAlert },
    info: { box: 'bg-brand-50 text-brand-800', Icon: Info },
    success: { box: 'bg-emerald-100 text-emerald-900', Icon: CircleCheck },
};

interface AlertProps {
    tone?: Tone;
    title?: string;
    icon?: ReactNode; // replaces the default icon of the tone
    action?: ReactNode; // for example a button on the right
    children?: ReactNode;
}

export function Alert({ tone = 'info', title, icon, action, children }: AlertProps) {
    const { box, Icon } = tones[tone];

    return (
        <div
            role={tone === 'error' ? 'alert' : 'status'}
            className={`flex items-start gap-3 rounded-lg p-4 text-sm ${box}`}
        >
            <span className="mt-0.5 shrink-0">{icon ?? <Icon className="h-5 w-5" aria-hidden="true" />}</span>

            <div className="min-w-0 flex-1">
                {title && <p className="font-semibold">{title}</p>}
                {children && <div className={title ? 'mt-0.5' : ''}>{children}</div>}
            </div>

            {action && <div className="shrink-0">{action}</div>}
        </div>
    );
}