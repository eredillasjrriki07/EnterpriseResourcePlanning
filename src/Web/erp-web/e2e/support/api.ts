import { expect, request, type APIRequestContext } from '@playwright/test';
import { E2E_PASSWORD, stamp, uniqueEmail } from './data';
import { env } from './env';
import { waitForLinks } from './mailpit';

export interface TestUser {
    id: string;
    email: string;
    displayName: string;
    password: string;
}

export class AdminApi {
    private readonly http: APIRequestContext;
    private readonly token: string;

    private constructor(http: APIRequestContext, token: string) {
        this.http = http;
        this.token = token;
    }

    static async signIn(): Promise<AdminApi> {
        const http = await request.newContext({ baseURL: env.apiUrl, ignoreHTTPSErrors: true });

        const response = await http.post('/api/v1/auth/login', {
            data: { email: env.adminEmail, password: env.adminPassword },
        });

        expect(response.status(), `Signing in as the administrator: ${await response.text()}`).toBe(200);

        const { accessToken } = (await response.json()) as { accessToken: string };

        return new AdminApi(http, accessToken);
    }

    dispose(): Promise<void> {
        return this.http.dispose();
    }

    private headers() {
        return { Authorization: `Bearer ${this.token}` };
    }

    async createRole(permissions: string[]): Promise<string> {
        const response = await this.http.post('/api/v1/roles', {
            headers: this.headers(),
            data: { name: `E2E role ${stamp()}`, description: 'Created by an end-to-end test', permissions },
        });

        expect(response.status(), await response.text()).toBe(201);

        return ((await response.json()) as { roleId: string }).roleId;
    }

    async inviteUser(email: string, displayName: string, roleIds: string[]): Promise<string> {
        const response = await this.http.post('/api/v1/users', {
            headers: this.headers(),
            data: { email, displayName, roleIds },
        });

        expect(response.status(), await response.text()).toBe(201);

        return ((await response.json()) as { userId: string }).userId;
    }

    async permissionDescription(code: string): Promise<string> {
        const response = await this.http.get('/api/v1/permissions', { headers: this.headers() });
        const catalog = (await response.json()) as { code: string; description: string }[];
        const found = catalog.find((permission) => permission.code === code);

        if (!found) {
            throw new Error(`The permission ${code} is not in the catalog.`);
        }

        return found.description;
    }

    // Invites a user, reads the invitation from Mailpit and accepts it. With "permissions", the user
    // gets a new role that holds exactly those permissions.
    async createActiveUser(options: { name?: string; permissions?: string[] } = {}): Promise<TestUser> {
        const email = uniqueEmail('user');
        const displayName = options.name ?? 'E2E User';
        const roleIds = options.permissions ? [await this.createRole(options.permissions)] : [];

        const id = await this.inviteUser(email, displayName, roleIds);

        const [link] = await waitForLinks(email, 'accept-invitation');
        const token = new URL(link).searchParams.get('token');

        const response = await this.http.post('/api/v1/auth/accept-invitation', {
            data: { token, password: E2E_PASSWORD },
        });

        expect(response.status(), await response.text()).toBe(204);

        return { id, email, displayName, password: E2E_PASSWORD };
    }
}