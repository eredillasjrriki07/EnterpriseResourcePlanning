let counter = 0;

// Unique within a run and across runs
export function stamp(): string {
    counter += 1;

    return `${Date.now().toString(36)}${counter}`;
}

export function uniqueEmail(label: string): string {
    return `e2e-${label}-${stamp()}@example.com`;
}

// 12 to 128 characters, and not on the list of common passwords
export const E2E_PASSWORD = 'correct horse battery staple 42';