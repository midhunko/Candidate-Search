import { Navigate } from 'react-router-dom';
import { useAppSelector } from '../../app/hooks';
import { ROUTES } from '../../config/routes';
import { RegisterForm, selectIsAuthenticated } from '../../features/auth';

export function RegisterPage() {
  const isAuthenticated = useAppSelector(selectIsAuthenticated);

  if (isAuthenticated) {
    return <Navigate to={ROUTES.CANDIDATES} replace />;
  }

  return <RegisterForm />;
}
