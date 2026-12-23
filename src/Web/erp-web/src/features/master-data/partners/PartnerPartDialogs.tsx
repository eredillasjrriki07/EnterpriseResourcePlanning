'use client';

import { useState } from 'react';
import { fieldError } from '@/lib/api/errors';
import type {
    AddressType,
    ContactPointType,
    ContactPointUsage,
    PartnerAddress,
    PartnerContactPoint,
    PartnerDetails,
    PartnerIdentifier,
    PartyIdentifierType,
} from '@/lib/api/masterDataTypes';
import { useSaveAddressMutation, useSaveContactPointMutation, useSaveIdentifierMutation } from '@/lib/api/partnersApi';
import { Checkbox } from '@/components/ui/Checkbox';
import { FormDialog } from '@/components/ui/FormDialog';
import { TextField } from '@/components/ui/TextField';
import { FormError } from '../shared/FormError';
import { OptionSelect } from '../shared/OptionSelect';
import { PeriodFields } from '../shared/PeriodFields';
import { orNull, upperOrNull } from '../shared/text';
import { useReload } from '../shared/useReload';
import { useSubmit } from '../shared/useSubmit';

const addressTypes: AddressType[] = ['Registered', 'Office', 'Billing', 'Shipping', 'RemitTo'];
const contactTypes: ContactPointType[] = ['Email', 'Phone', 'Website'];
const contactUsages: ContactPointUsage[] = ['General', 'Sales', 'Purchasing', 'Billing', 'Support'];
const identifierTypes: PartyIdentifierType[] = ['TaxId', 'Vat', 'CompanyRegistration', 'NationalId', 'Other'];

interface PartDialogProps<T> {
    partner: PartnerDetails;
    value: T | null; // null = a new one
    onClose: () => void;
}

export function AddressDialog({ partner, value, onClose }: PartDialogProps<PartnerAddress>) {
    const [saveAddress] = useSaveAddressMutation();
    const reload = useReload('Partner', onClose);
    const { submit, busy, error } = useSubmit();

    const [form, setForm] = useState({
        type: value?.type ?? ('Office' as AddressType),
        addressee: value?.addressee ?? '',
        line1: value?.line1 ?? '',
        line2: value?.line2 ?? '',
        line3: value?.line3 ?? '',
        city: value?.city ?? '',
        adminArea: value?.adminArea ?? '',
        postalCode: value?.postalCode ?? '',
        countryCode: value?.countryCode ?? '',
        deliveryInstructions: value?.deliveryInstructions ?? '',
        validFrom: value?.validFrom ?? '',
        validTo: value?.validTo ?? '',
        isDefault: value?.isDefault ?? false,
    });

    const set = (change: Partial<typeof form>) => setForm((now) => ({ ...now, ...change }));

    async function onSubmit() {
        const saved = await submit(
            () =>
                saveAddress({
                    partnerId: partner.id,
                    version: partner.version,
                    id: value?.id,
                    address: {
                        type: form.type,
                        addressee: orNull(form.addressee),
                        line1: form.line1.trim(),
                        line2: orNull(form.line2),
                        line3: orNull(form.line3),
                        city: form.city.trim(),
                        adminArea: orNull(form.adminArea),
                        postalCode: orNull(form.postalCode),
                        countryCode: form.countryCode.trim().toUpperCase(),
                        deliveryInstructions: orNull(form.deliveryInstructions),
                        validFrom: form.validFrom || null,
                        validTo: form.validTo || null,
                        isDefault: form.isDefault,
                    },
                }).unwrap(),
            value ? 'Saved.' : 'Address added.',
        );

        if (saved) onClose();
    }

    return (
        <FormDialog
            title={value ? 'Edit address' : 'Add an address'}
            submitLabel={value ? 'Save changes' : 'Add address'}
            loading={busy}
            onSubmit={onSubmit}
            onClose={onClose}
        >
            <FormError error={error} onReload={reload} />

            <div className="grid gap-5 sm:grid-cols-2">
                <OptionSelect label="Type" options={addressTypes} value={form.type} onChange={(type) => set({ type })} />
                <TextField label="Addressee" value={form.addressee} onChange={(e) => set({ addressee: e.target.value })} />
            </div>

            <TextField label="Address line 1" required value={form.line1} onChange={(e) => set({ line1: e.target.value })} />

            <div className="grid gap-5 sm:grid-cols-2">
                <TextField label="Address line 2" value={form.line2} onChange={(e) => set({ line2: e.target.value })} />
                <TextField label="Address line 3" value={form.line3} onChange={(e) => set({ line3: e.target.value })} />
                <TextField label="City" required value={form.city} onChange={(e) => set({ city: e.target.value })} />
                <TextField label="State or province" value={form.adminArea} onChange={(e) => set({ adminArea: e.target.value })} />
                <TextField label="Postal code" value={form.postalCode} onChange={(e) => set({ postalCode: e.target.value })} />
                <CountryField value={form.countryCode} onChange={(countryCode) => set({ countryCode })} error={fieldError(error, 'countryCode')} />
            </div>

            <TextField
                label="Delivery instructions"
                value={form.deliveryInstructions}
                onChange={(e) => set({ deliveryInstructions: e.target.value })}
            />

            <PeriodFields
                from={form.validFrom}
                to={form.validTo}
                onFrom={(validFrom) => set({ validFrom })}
                onTo={(validTo) => set({ validTo })}
            />

            <Checkbox
                label="Default"
                hint="The first choice among the addresses of this type."
                checked={form.isDefault}
                onChange={(e) => set({ isDefault: e.target.checked })}
            />
        </FormDialog>
    );
}

interface CountryFieldProps {
    label?: string;
    value: string;
    error?: string;
    onChange: (code: string) => void;
}

function CountryField({ label = 'Country', value, error, onChange }: CountryFieldProps) {
    return (
        <TextField
            label={label}
            required
            minLength={2}
            maxLength={2}
            pattern="[A-Za-z]{2}"
            title="Two letters, for example PH"
            value={value}
            onChange={(e) => onChange(e.target.value)}
            error={error}
            hint="Two letters, for example PH."
        />
    );
}

export function ContactPointDialog({ partner, value, onClose }: PartDialogProps<PartnerContactPoint>) {
    const [saveContact] = useSaveContactPointMutation();
    const reload = useReload('Partner', onClose);
    const { submit, busy, error } = useSubmit();

    const [type, setType] = useState<ContactPointType>(value?.type ?? 'Email');
    const [text, setText] = useState(value?.value ?? '');
    const [usage, setUsage] = useState<ContactPointUsage>(value?.usage ?? 'General');
    const [isPreferred, setIsPreferred] = useState(value?.isPreferred ?? false);
    const [validFrom, setValidFrom] = useState(value?.validFrom ?? '');
    const [validTo, setValidTo] = useState(value?.validTo ?? '');

    async function onSubmit() {
        const saved = await submit(
            () =>
                saveContact({
                    partnerId: partner.id,
                    version: partner.version,
                    id: value?.id,
                    contactPoint: {
                        type,
                        value: text.trim(),
                        usage,
                        isPreferred,
                        validFrom: validFrom || null,
                        validTo: validTo || null,
                    },
                }).unwrap(),
            value ? 'Saved.' : 'Contact added.',
        );

        if (saved) onClose();
    }

    return (
        <FormDialog
            title={value ? 'Edit contact' : 'Add a contact'}
            submitLabel={value ? 'Save changes' : 'Add contact'}
            loading={busy}
            onSubmit={onSubmit}
            onClose={onClose}
        >
            <FormError error={error} onReload={reload} />

            <div className="grid gap-5 sm:grid-cols-2">
                <OptionSelect label="Type" options={contactTypes} value={type} onChange={setType} />
                <OptionSelect label="Used for" options={contactUsages} value={usage} onChange={setUsage} />
            </div>

            <TextField
                label={type}
                required
                placeholder={{ Email: 'name@company.com', Phone: '+63 2 8123 4567', Website: 'https://company.com' }[type]}
                value={text}
                onChange={(e) => setText(e.target.value)}
            />

            <PeriodFields from={validFrom} to={validTo} onFrom={setValidFrom} onTo={setValidTo} />

            <Checkbox label="Preferred" checked={isPreferred} onChange={(e) => setIsPreferred(e.target.checked)} />
        </FormDialog>
    );
}

export function IdentifierDialog({ partner, value, onClose }: PartDialogProps<PartnerIdentifier>) {
    const [saveIdentifier] = useSaveIdentifierMutation();
    const reload = useReload('Partner', onClose);
    const { submit, busy, error } = useSubmit();

    const [type, setType] = useState<PartyIdentifierType>(value?.type ?? 'TaxId');
    const [issuingCountry, setIssuingCountry] = useState(value?.issuingCountry ?? '');
    const [text, setText] = useState(value?.value ?? '');
    const [validFrom, setValidFrom] = useState(value?.validFrom ?? '');
    const [validTo, setValidTo] = useState(value?.validTo ?? '');

    async function onSubmit() {
        const saved = await submit(
            () =>
                saveIdentifier({
                    partnerId: partner.id,
                    version: partner.version,
                    id: value?.id,
                    identifier: {
                        type,
                        issuingCountry: upperOrNull(issuingCountry) ?? '',
                        value: text.trim(),
                        validFrom: validFrom || null,
                        validTo: validTo || null,
                    },
                }).unwrap(),
            value ? 'Saved.' : 'Identifier added.',
        );

        if (saved) onClose();
    }

    return (
        <FormDialog
            title={value ? 'Edit identifier' : 'Add an identifier'}
            submitLabel={value ? 'Save changes' : 'Add identifier'}
            loading={busy}
            onSubmit={onSubmit}
            onClose={onClose}
        >
            <FormError error={error} onReload={reload} />

            <div className="grid gap-5 sm:grid-cols-2">
                <OptionSelect label="Type" options={identifierTypes} value={type} onChange={setType} />
                <CountryField label="Issued in" value={issuingCountry} onChange={setIssuingCountry} error={fieldError(error, 'issuingCountry')} />
            </div>

            <TextField label="Number" required value={text} onChange={(e) => setText(e.target.value)} />

            <PeriodFields from={validFrom} to={validTo} onFrom={setValidFrom} onTo={setValidTo} />
        </FormDialog>
    );
}
