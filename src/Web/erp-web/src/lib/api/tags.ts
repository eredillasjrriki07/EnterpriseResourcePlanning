// Reload only when the change worked. After a failed save (a conflict, for example) the screen
// must keep what the person typed, so nothing is reloaded.
export function whenOk<Tag>(...tags: Tag[]) {
    return (_result: unknown, error: unknown): Tag[] => (error ? [] : tags);
}
