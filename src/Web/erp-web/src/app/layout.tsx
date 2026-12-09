import type { Metadata } from 'next';
import { Inter } from 'next/font/google';
import type { ReactNode } from 'react';
import { AuthBootstrap } from '@/components/providers/AuthBootstrap';
import { StoreProvider } from '@/components/providers/StoreProvider';
import './globals.css';

const inter = Inter({ subsets: ['latin'], variable: '--font-inter' });

export const metadata: Metadata = {
  title: 'ERP',
  description: 'ERP system',
};

export default function RootLayout({ children }: { children: ReactNode }) {
  return (
    <html lang="en" className={inter.variable}>
      <body className="min-h-screen bg-canvas font-sans text-ink-900 antialiased">
        <StoreProvider>
          {/* Before anything is shown, find out whether the browser still has a session */}
          <AuthBootstrap>{children}</AuthBootstrap>
        </StoreProvider>
      </body>
    </html>
  );
}