'use client';

import { useParams } from 'next/navigation';
import { useGetPartnerQuery, useSetPartnerActiveMutation } from '@/lib/api/partnersApi';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { MasterDataPermissions as P } from '@/lib/permissions';
import { Avatar } from '@/components/ui/Avatar';
import { HistoryPanel } from '../audit/HistoryPanel';
import { ActiveButton } from '../shared/ActiveButton';
import { AttachmentsPanel } from '../shared/AttachmentsPanel';
import { FormError } from '../shared/FormError';
import { Loading } from '../shared/Loading';
import { RecordHeader } from '../shared/RecordHeader';
import { RecordMissing } from '../shared/RecordMissing';
import { useSubmit } from '../shared/useSubmit';
import { PartnerDetailsPanel } from './PartnerDetailsPanel';
import { AddressesPanel, ContactPointsPanel, IdentifiersPanel } from './PartnerPartPanels';
import { PartnerRolesPanel } from './PartnerRolesPanel';
import { RelationshipsPanel } from './RelationshipsPanel';

const list = { label: 'Business partners', href: '/master-data/business-partners' };

export function PartnerDetailView() {
    const { id } = useParams<{ id: string }>();
    const { can } = usePermissions();
    const { currentData: partner, isError, error, refetch } = useGetPartnerQuery(id);
    const [setActive, { isLoading: changing }] = useSetPartnerActiveMutation();
    const { submit, error: actionError } = useSubmit();

    if (!partner) {
        return isError ? <RecordMissing what="partner" back={list} error={error} onRetry={refetch} /> : <Loading />;
    }

    const active = partner.status === 'Active';

    return (
        <>
            <RecordHeader
                list={list}
                name={partner.displayName}
                status={partner.status}
                subtitle={`${partner.partnerCode} · ${partner.partyType}`}
                avatar={<Avatar name={partner.displayName} size="lg" muted={!active} />}
            >
                <ActiveButton
                    name={partner.displayName}
                    active={active}
                    canDeactivate={can(P.BusinessPartnersDeactivate)}
                    canReactivate={can(P.BusinessPartnersReactivate)}
                    busy={changing}
                    onChange={(next) =>
                        submit(
                            () => setActive({ partnerId: partner.id, active: next }).unwrap(),
                            next ? 'The partner was reactivated.' : 'The partner was deactivated.',
                        )
                    }
                >
                    It can no longer be changed or chosen for new documents until you reactivate it.
                </ActiveButton>
            </RecordHeader>

            <FormError error={actionError} />

            <div className="mt-6 grid grid-cols-1 items-start gap-6 xl:grid-cols-[minmax(0,1fr)_20rem]">
                <div className="space-y-6">
                    <PartnerDetailsPanel
                        key={partner.version}
                        partner={partner}
                        canEdit={active && can(P.BusinessPartnersUpdate)}
                        onReload={refetch}
                    />
                    <AddressesPanel partner={partner} />
                    <ContactPointsPanel partner={partner} />
                    <RelationshipsPanel partner={partner} />
                    <IdentifiersPanel partner={partner} />
                    <AttachmentsPanel ownerType="BusinessPartner" ownerId={partner.id} />
                </div>

                <div className="space-y-6">
                    <PartnerRolesPanel partner={partner} />
                    <HistoryPanel subjectType="BusinessPartner" subjectId={partner.id} version={partner.version} />
                </div>
            </div>
        </>
    );
}
