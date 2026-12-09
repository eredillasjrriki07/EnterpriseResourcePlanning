import { createApi } from '@reduxjs/toolkit/query/react';
import { baseQueryWithReauth } from './baseQuery';

export const api = createApi({
  reducerPath: 'api',
  baseQuery: baseQueryWithReauth,
  // Tags decide which cached answers to refetch after a change
  tagTypes: ['Me', 'Users', 'User', 'Roles', 'Role', 'Permissions', 'Sessions', 'Audit'],
  endpoints: () => ({}),
});