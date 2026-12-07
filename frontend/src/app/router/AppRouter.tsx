import { Navigate, Route, Routes } from 'react-router-dom';
import { ROUTES } from '../../config/routes';
import { LoginPage } from '../../pages/auth/LoginPage';
import { RegisterPage } from '../../pages/auth/RegisterPage';
import { CandidateSearchPage } from '../../pages/candidates/CandidateSearchPage';
import { ProtectedRoute } from './ProtectedRoute';

export function AppRouter() {
  return (
    <Routes>
      <Route path={ROUTES.LOGIN} element={<LoginPage />} />
      <Route path={ROUTES.REGISTER} element={<RegisterPage />} />

      <Route element={<ProtectedRoute />}>
        <Route path={ROUTES.CANDIDATES} element={<CandidateSearchPage />} />
      </Route>

      <Route path="*" element={<Navigate to={ROUTES.CANDIDATES} replace />} />
    </Routes>
  );
}
