import { createApi } from '@reduxjs/toolkit/query/react';
import { baseQueryWithReauth } from './baseQuery';

export const api = createApi({
  reducerPath: 'api',
  baseQuery: baseQueryWithReauth,
  // Tags decide which cached answers to refetch after a change
  tagTypes: [
    'Me', 'Users', 'User', 'UserSessions', 'Roles', 'Role', 'Permissions', 'Sessions', 'Audit',
    // Master Data
    'Partners', 'Partner', 'Items', 'Item', 'Categories', 'Category', 'Attributes',
    'UomClasses', 'UomConversions', 'Attachments', 'Imports', 'Import',
  ],
  endpoints: () => ({}),
});