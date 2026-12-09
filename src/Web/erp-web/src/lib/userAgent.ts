export function describeUserAgent(userAgent: string | null | undefined): string {
    if (!userAgent) return 'Unknown device';

    const browser = /Edg\//.test(userAgent)
        ? 'Edge'
        : /OPR\/|Opera/.test(userAgent)
            ? 'Opera'
            : /Firefox\/|FxiOS\//.test(userAgent)
                ? 'Firefox'
                : /Chrome\/|CriOS\//.test(userAgent)
                    ? 'Chrome'
                    : /Safari\//.test(userAgent)
                        ? 'Safari'
                        : null;

    // iPhone and Android user agents also contain "Mac OS X" and "Linux", so they are checked first
    const system = /iPhone/.test(userAgent)
        ? 'iPhone'
        : /iPad/.test(userAgent)
            ? 'iPad'
            : /Android/.test(userAgent)
                ? 'Android'
                : /Windows/.test(userAgent)
                    ? 'Windows'
                    : /Mac OS X|Macintosh/.test(userAgent)
                        ? 'macOS'
                        : /Linux/.test(userAgent)
                            ? 'Linux'
                            : null;

    if (browser && system) return `${browser} on ${system}`;

    // Not a browser (Postman, curl, a script): show the first word of what it sent
    return browser ?? system ?? userAgent.split(/[\s/]/)[0].slice(0, 30);
}