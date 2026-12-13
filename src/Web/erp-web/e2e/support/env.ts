export const env = {
    webUrl: process.env.E2E_WEB_URL ?? 'https://localhost:3000',
    apiUrl: process.env.E2E_API_URL ?? 'https://localhost:7087',
    mailpitUrl: process.env.E2E_MAILPIT_URL ?? 'http://localhost:8025',
    adminEmail: process.env.E2E_ADMIN_EMAIL ?? 'admin@erp.local',

    // The password the administrator uses now, after the forced change on the first sign-in
    get adminPassword(): string {
        const value = process.env.E2E_ADMIN_PASSWORD;

        if (!value) {
            throw new Error('Set E2E_ADMIN_PASSWORD to the current password of the administrator.');
        }

        return value;
    },
};