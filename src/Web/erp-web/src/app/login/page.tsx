import { Suspense } from 'react';
import { GuestGuard } from '@/components/auth/GuestGuard';
import { FreshOnVisit } from '@/components/providers/FreshOnVisit';
import { Logo } from '@/components/ui/Logo';
import { LoginForm } from '@/features/auth/LoginForm';

export default function LoginPage() {
    return (
        // GuestGuard reads the address (?next=), which Next.js requires to be inside a Suspense
        <Suspense>
            <GuestGuard>
                <div className="grid min-h-screen lg:grid-cols-[48fr_52fr]">
                    <aside className="bg-grid hidden flex-col justify-between bg-ink-900 p-16 lg:flex">
                        <Logo onDark />

                        <div>
                            <h1 className="max-w-xl text-5xl font-bold leading-[1.1] tracking-tight text-white">
                                One account for every module of your ERP.
                            </h1>
                            <p className="mt-6 max-w-md text-lg leading-relaxed text-slate-300">
                                Procurement, Sales, Inventory and more all check the same roles and permissions, so
                                access is managed in one place.
                            </p>
                        </div>

                        <p className="text-sm text-slate-400">Accounts are created by invitation only.</p>
                    </aside>

                    <main className="flex items-center justify-center bg-canvas px-6 py-12">
                        <div className="w-full max-w-[26rem]">
                            <div className="mb-10 lg:hidden">
                                <Logo />
                            </div>

                            <h2 className="text-3xl font-bold tracking-tight">Sign in</h2>
                            <p className="mt-2 text-slate-500">Use the email address your administrator invited.</p>

                            <div className="mt-8">
                                {/* A password typed here is gone when the person leaves the page and comes back */}
                                <FreshOnVisit>
                                    <LoginForm />
                                </FreshOnVisit>
                            </div>

                            <p className="mt-8 text-sm leading-relaxed text-slate-500">
                                Having trouble? After 5 failed attempts an account locks for 15 minutes. An
                                administrator can unlock it sooner.
                            </p>
                        </div>
                    </main>
                </div>
            </GuestGuard>
        </Suspense>
    );
}