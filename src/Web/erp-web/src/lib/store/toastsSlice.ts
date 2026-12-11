import { createSlice, nanoid, type PayloadAction } from '@reduxjs/toolkit';

export type ToastTone = 'success' | 'error' | 'info';

export interface Toast {
    id: string;
    tone: ToastTone;
    message: string;
}

const MAX_VISIBLE = 4;

const toastsSlice = createSlice({
    name: 'toasts',
    initialState: [] as Toast[],
    reducers: {
        toastAdded: {
            reducer(state, action: PayloadAction<Toast>) {
                state.push(action.payload);

                // Never pile up: the oldest one goes first
                if (state.length > MAX_VISIBLE) {
                    state.shift();
                }
            },
            prepare: (tone: ToastTone, message: string) => ({
                payload: { id: nanoid(), tone, message } satisfies Toast,
            }),
        },

        toastDismissed: (state, action: PayloadAction<string>) =>
            state.filter((toast) => toast.id !== action.payload),
    },
});

export const { toastAdded, toastDismissed } = toastsSlice.actions;
export default toastsSlice.reducer;