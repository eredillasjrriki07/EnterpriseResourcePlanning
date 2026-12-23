'use client';

import { TextField } from '@/components/ui/TextField';

interface PeriodFieldsProps {
    from: string;
    to: string;
    onFrom: (day: string) => void;
    onTo: (day: string) => void;
}

export function PeriodFields({ from, to, onFrom, onTo }: PeriodFieldsProps) {
    return (
        <div className="grid gap-5 sm:grid-cols-2">
            <TextField label="Valid from" type="date" value={from} onChange={(e) => onFrom(e.target.value)} />
            <TextField label="Valid to" type="date" min={from || undefined} value={to} onChange={(e) => onTo(e.target.value)} />
        </div>
    );
}
