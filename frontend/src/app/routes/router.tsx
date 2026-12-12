import { createBrowserRouter } from 'react-router'
import { CreateTenantPage } from '@/pages/CreateTenantPage'
import { EditTenantPage } from '@/pages/EditTenantPage'
import { HomePage } from '@/pages/HomePage'
import { NotFoundPage } from '@/pages/NotFoundPage'
import { TenantsPage } from '@/pages/TenantsPage'
import { WorkspacePage } from '@/pages/WorkspacePage'
import { WorkspacesPage } from '@/pages/WorkspacesPage'
import { AppLayout } from '../layouts/AppLayout'
import { RequireAuth } from './RequireAuth'
import { RequireRole } from './RequireRole'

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
      { path: 'workspaces/:tenantId', element: <WorkspacePage /> },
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
