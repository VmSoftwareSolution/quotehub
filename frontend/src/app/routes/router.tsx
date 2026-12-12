import { createBrowserRouter } from 'react-router'
import { CreateTenantPage } from '@/pages/CreateTenantPage'
import { HomePage } from '@/pages/HomePage'
import { NotFoundPage } from '@/pages/NotFoundPage'
import { TenantsPage } from '@/pages/TenantsPage'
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
      { path: '*', element: <NotFoundPage /> },
    ],
  },
])
