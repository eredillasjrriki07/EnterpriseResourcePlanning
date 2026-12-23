// The name the API gave the file. "filename*" comes first, because only that one can hold every letter.
export function fileNameFrom(contentDisposition: string | null | undefined): string | null {
    const header = contentDisposition ?? '';
    const encoded = /filename\*=UTF-8''([^;]+)/i.exec(header)?.[1];

    if (encoded) {
        try {
            return decodeURIComponent(encoded);
        } catch {
            // A broken name: use the plain one below
        }
    }

    return /filename="?([^";]+)"?/i.exec(header)?.[1] ?? null;
}

// Hands a file to the browser, which saves it in the downloads folder
export function saveFile(content: Blob, fileName: string): void {
    const url = URL.createObjectURL(content);
    const link = document.createElement('a');

    link.href = url;
    link.download = fileName;
    document.body.append(link);
    link.click();
    link.remove();

    // Not at once: some browsers start the download a moment later
    setTimeout(() => URL.revokeObjectURL(url), 10_000);
}
