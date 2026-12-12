import { createBrowserRouter } from 'react-router'
import { CreateQuoteReasonPage } from '@/pages/CreateQuoteReasonPage'
import { CreateTenantPage } from '@/pages/CreateTenantPage'
import { CreateUserPage } from '@/pages/CreateUserPage'
import { EditQuoteReasonPage } from '@/pages/EditQuoteReasonPage'
import { EditTenantPage } from '@/pages/EditTenantPage'
import { EditUserPage } from '@/pages/EditUserPage'
import { HomePage } from '@/pages/HomePage'
import { NotFoundPage } from '@/pages/NotFoundPage'
import { QuoteReasonsPage } from '@/pages/QuoteReasonsPage'
import { TenantsPage } from '@/pages/TenantsPage'
import { UsersPage } from '@/pages/UsersPage'
import { WorkspacePage } from '@/pages/WorkspacePage'
import { WorkspacesPage } from '@/pages/WorkspacesPage'
import { AppLayout } from '../layouts/AppLayout'
import { WorkspaceLayout } from '../layouts/WorkspaceLayout'
import { RequireAuth } from './RequireAuth'
import { RequireRole } from './RequireRole'
import { RequireWorkspaceRole } from './RequireWorkspaceRole'

export const router = createBrowserRouter([
  {
    element: (
      <RequireAuth>
        <AppLayout />
      </RequireAuth>
    ),
    children: [
      { index: true, element: <HomePage /> },
      { path: 'workspaces', element: <WorkspacesPage /> },
      {
        path: 'workspaces/:tenantId',
        element: <WorkspaceLayout />,
        children: [
          { index: true, element: <WorkspacePage /> },
          { path: 'quote-reasons', element: <QuoteReasonsPage /> },
          { path: 'quote-reasons/new', element: <CreateQuoteReasonPage /> },
          { path: 'quote-reasons/:quoteReasonId/edit', element: <EditQuoteReasonPage /> },
          {
            path: 'users',
            element: (
              <RequireWorkspaceRole role="admin">
                <UsersPage />
              </RequireWorkspaceRole>
            ),
          },
          {
            path: 'users/new',
            element: (
              <RequireWorkspaceRole role="admin">
                <CreateUserPage />
              </RequireWorkspaceRole>
            ),
          },
          {
            path: 'users/:userId/edit',
            element: (
              <RequireWorkspaceRole role="admin">
                <EditUserPage />
              </RequireWorkspaceRole>
            ),
          },
        ],
      },
      {
        path: 'admin/tenants',
        element: (
          <RequireRole role="super_admin">
            <TenantsPage />
          </RequireRole>
        ),
      },
      {
        path: 'admin/tenants/new',
        element: (
          <RequireRole role="super_admin">
            <CreateTenantPage />
          </RequireRole>
        ),
      },
      {
        path: 'admin/tenants/:tenantId/edit',
        element: (
          <RequireRole role="super_admin">
            <EditTenantPage />
          </RequireRole>
        ),
      },
      { path: '*', element: <NotFoundPage /> },
    ],
  },
])
