import { combineReducers, configureStore, type UnknownAction } from '@reduxjs/toolkit';
import { api } from '@/lib/api/api';
import authReducer, { signedOut } from './authSlice';
import toastsReducer from './toastsSlice';

const appReducer = combineReducers({
  [api.reducerPath]: api.reducer,
  auth: authReducer,
  toasts: toastsReducer,
});

// When someone signs out, EVERYTHING is forgotten, including the cached answers of the API.
// Otherwise the next person to sign in on this computer could briefly see the previous user's data.
const rootReducer = (state: ReturnType<typeof appReducer> | undefined, action: UnknownAction) =>
  appReducer(signedOut.match(action) ? undefined : state, action);

// A function, so every browser tab gets its own store (and a server render never shares one)
export const makeStore = () =>
  configureStore({
    reducer: rootReducer,
    middleware: (getDefaultMiddleware) => getDefaultMiddleware().concat(api.middleware),
  });

export type AppStore = ReturnType<typeof makeStore>;
export type RootState = ReturnType<AppStore['getState']>;
export type AppDispatch = AppStore['dispatch'];