import { ButtonLink } from '@/components/ui/Button';
import { Card } from '@/components/ui/Card';
import { Logo } from '@/components/ui/Logo';

export default function NotFound() {
    return (
        <div className="flex min-h-screen flex-col">
            <header className="px-8 py-6">
                <Logo />
            </header>

            <main className="flex flex-1 items-start justify-center px-4 pt-8">
                <Card className="w-full max-w-md p-8 text-center">
                    <p className="text-sm font-semibold text-brand-700">404</p>
                    <h1 className="mt-2 text-2xl font-bold tracking-tight">Page not found</h1>
                    <p className="mt-2 text-slate-500">The page you are looking for does not exist or was moved.</p>

                    <div className="mt-6">
                        <ButtonLink href="/">Go to Home</ButtonLink>
                    </div>
                </Card>
            </main>
        </div>
    );
}