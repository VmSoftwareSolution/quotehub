import { createBrowserRouter } from 'react-router'
import { BillingProfilePage } from '@/pages/BillingProfilePage'
import { ClientsPage } from '@/pages/ClientsPage'
import { CreateClientPage } from '@/pages/CreateClientPage'
import { CreateQuotePage } from '@/pages/CreateQuotePage'
import { CreateQuoteReasonPage } from '@/pages/CreateQuoteReasonPage'
import { CreateTenantPage } from '@/pages/CreateTenantPage'
import { CreateUserPage } from '@/pages/CreateUserPage'
import { EditClientPage } from '@/pages/EditClientPage'
import { EditQuotePage } from '@/pages/EditQuotePage'
import { EditQuoteReasonPage } from '@/pages/EditQuoteReasonPage'
import { EditTenantPage } from '@/pages/EditTenantPage'
import { EditUserPage } from '@/pages/EditUserPage'
import { HomePage } from '@/pages/HomePage'
import { NotFoundPage } from '@/pages/NotFoundPage'
import { QuoteDetailPage } from '@/pages/QuoteDetailPage'
import { QuoteReasonsPage } from '@/pages/QuoteReasonsPage'
import { QuotesPage } from '@/pages/QuotesPage'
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
          { path: 'quotes', element: <QuotesPage /> },
          { path: 'quotes/new', element: <CreateQuotePage /> },
          { path: 'quotes/:quoteId', element: <QuoteDetailPage /> },
          { path: 'quotes/:quoteId/edit', element: <EditQuotePage /> },
          { path: 'clients', element: <ClientsPage /> },
          { path: 'clients/new', element: <CreateClientPage /> },
          { path: 'clients/:clientId/edit', element: <EditClientPage /> },
          { path: 'billing-profile', element: <BillingProfilePage /> },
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
