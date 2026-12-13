import { expect } from '@playwright/test';
import { env } from './env';

export type LinkPath = 'accept-invitation' | 'reset-password';

interface MessageSummary {
    ID: string;
    Created?: string;
}

interface MessageDetails {
    Text?: string;
    HTML?: string;
}

async function getJson<T>(path: string): Promise<T> {
    const response = await fetch(`${env.mailpitUrl}${path}`);

    if (!response.ok) {
        throw new Error(`Mailpit answered ${response.status} for ${path}`);
    }

    return (await response.json()) as T;
}

// The links in the emails sent to one address, newest first
async function linksSentTo(address: string, path: LinkPath): Promise<string[]> {
    const search = await getJson<{ messages?: MessageSummary[] }>(
        `/api/v1/search?query=${encodeURIComponent(`to:${address}`)}`,
    );

    const messages = [...(search.messages ?? [])].sort(
        (a, b) => Date.parse(b.Created ?? '') - Date.parse(a.Created ?? ''),
    );

    const pattern = new RegExp(`https?://[^\\s<>"]+/${path}\\?[^\\s<>"]+`);
    const links: string[] = [];

    for (const message of messages) {
        const details = await getJson<MessageDetails>(`/api/v1/message/${message.ID}`);
        const match = pattern.exec(`${details.Text ?? ''} ${details.HTML ?? ''}`);

        if (match) {
            links.push(match[0].replace(/[.,;)]+$/, '').replace(/&amp;/g, '&'));
        }
    }

    return links;
}

// The API sends emails a moment after the request, so wait until enough of them have arrived
export async function waitForLinks(address: string, path: LinkPath, count = 1): Promise<string[]> {
    let links: string[] = [];

    await expect
        .poll(
            async () => {
                links = await linksSentTo(address, path);
                return links.length;
            },
            { message: `Waiting for ${count} "${path}" email(s) to ${address}`, timeout: 30_000 },
        )
        .toBeGreaterThanOrEqual(count);

    return links;
}