import { PageHeader } from '@/components/layout/PageHeader';
import { PlaceholderPanel } from '@/components/ui/PlaceholderPanel';

export default function AccountPage() {
    return (
        <main className="min-w-0 flex-1 px-8 py-10 lg:px-12">
            <PageHeader title="My account" description="Your profile, password and signed-in devices." />
            <PlaceholderPanel title="Built in Part 2">
                Your profile, your effective permissions, the change-password form and your signed-in devices
                go here.
            </PlaceholderPanel>
        </main>
    );
}