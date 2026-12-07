import { Navigate, Outlet } from 'react-router-dom';
import { ROUTES } from '../../config/routes';
import { selectIsAuthenticated } from '../../features/auth';
import { useAppSelector } from '../hooks';

export function ProtectedRoute() {
  const isAuthenticated = useAppSelector(selectIsAuthenticated);

  if (!isAuthenticated) {
    return <Navigate to={ROUTES.LOGIN} replace />;
  }

  return <Outlet />;
}
