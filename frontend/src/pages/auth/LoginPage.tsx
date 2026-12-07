import { Navigate } from 'react-router-dom';
import { useAppSelector } from '../../app/hooks';
import { ROUTES } from '../../config/routes';
import { LoginForm, selectIsAuthenticated } from '../../features/auth';

export function LoginPage() {
  const isAuthenticated = useAppSelector(selectIsAuthenticated);

  if (isAuthenticated) {
    return <Navigate to={ROUTES.CANDIDATES} replace />;
  }

  return <LoginForm />;
}
