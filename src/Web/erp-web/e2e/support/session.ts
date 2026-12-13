import { request, type BrowserContext } from '@playwright/test';
import { env } from './env';

// Signs in through the API and gives the browser the refresh cookie. The page then signs itself in
// when it loads, exactly as it does after a reload. Every call makes a new session, so tests never
// share one (sharing a refresh cookie would look like a stolen token to the API).
export async function signInAs(context: BrowserContext, email: string, password: string): Promise<void> {
    const http = await request.newContext({ baseURL: env.apiUrl, ignoreHTTPSErrors: true });
    const response = await http.post('/api/v1/auth/login', { data: { email, password } });

    if (!response.ok()) {
        throw new Error(`Signing in as ${email} failed with ${response.status()}: ${await response.text()}`);
    }

    const { cookies } = await http.storageState();

    await context.addCookies(cookies);
    await http.dispose();
}