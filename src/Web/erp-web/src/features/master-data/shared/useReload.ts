'use client';

import { api } from '@/lib/api/api';
import { useAppDispatch } from '@/lib/store/hooks';

type Tag = 'UomClasses' | 'UomConversions' | 'Attributes' | 'Category' | 'Partner' | 'Item' | 'Attachments';

// For "Reload" after a conflict in a window: asks the API for the record again, then closes the window
export function useReload(tag: Tag, onClose: () => void): () => void {
    const dispatch = useAppDispatch();

    return () => {
        dispatch(api.util.invalidateTags([tag]));
        onClose();
    };
}
