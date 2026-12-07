import { zodResolver } from '@hookform/resolvers/zod';
import {
  Alert,
  Box,
  Button,
  Card,
  CardContent,
  CircularProgress,
  Link,
  Stack,
  TextField,
  Typography,
} from '@mui/material';
import { useForm } from 'react-hook-form';
import { useDispatch } from 'react-redux';
import { Link as RouterLink, useLocation, useNavigate } from 'react-router-dom';
import { ROUTES } from '../../../config/routes';
import { getApiErrorMessage } from '../../../utils/errorParser';
import { useLoginMutation } from '../api/authApi';
import { loginSchema, type LoginFormValues } from '../schemas/auth.schemas';
import { setToken } from '../store/authSlice';

interface LocationState {
  registeredEmail?: string;
}

export function LoginForm() {
  const dispatch = useDispatch();
  const navigate = useNavigate();
  const location = useLocation();
  const state = location.state as LocationState | null;

  const [login, { isLoading, error }] = useLoginMutation();

  const {
    register,
    handleSubmit,
    setValue,
    formState: { errors },
  } = useForm<LoginFormValues>({
    resolver: zodResolver(loginSchema),
    defaultValues: {
      email: state?.registeredEmail ?? '',
      password: '',
    },
  });

  const onSubmit = async (values: LoginFormValues) => {
    try {
      const response = await login(values).unwrap();
      dispatch(setToken(response.token));
      navigate(ROUTES.CANDIDATES, { replace: true });
    } catch {
      // Handled reactively via RTK Query `error` state below.
    }
  };

  const fillDemoUser = () => {
    setValue('email', 'demo@example.com', { shouldValidate: true });
    setValue('password', 'Password@123', { shouldValidate: true });
  };

  return (
    <Box
      sx={{
        minHeight: '100vh',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        bgcolor: 'grey.100',
        p: 2,
      }}
    >
      <Card sx={{ width: '100%', maxWidth: 420 }} elevation={3}>
        <CardContent sx={{ p: 4 }}>
          <Stack spacing={2.5} component="form" onSubmit={handleSubmit(onSubmit)} noValidate>
            <Box>
              <Typography variant="h5" fontWeight={700} gutterBottom>
                Sign in
              </Typography>
              <Typography variant="body2" color="text.secondary">
                Sign in to search and filter candidate profiles.
              </Typography>
            </Box>

            {state?.registeredEmail && (
              <Alert severity="success">
                Account created for {state.registeredEmail}. Please sign in.
              </Alert>
            )}

            {error && <Alert severity="error">{getApiErrorMessage(error, 'Login failed.')}</Alert>}

            <TextField
              label="Email"
              type="email"
              autoComplete="email"
              fullWidth
              error={Boolean(errors.email)}
              helperText={errors.email?.message}
              {...register('email')}
            />

            <TextField
              label="Password"
              type="password"
              autoComplete="current-password"
              fullWidth
              error={Boolean(errors.password)}
              helperText={errors.password?.message}
              {...register('password')}
            />

            <Button
              type="submit"
              variant="contained"
              size="large"
              fullWidth
              disabled={isLoading}
            >
              {isLoading ? <CircularProgress size={24} color="inherit" /> : 'Login'}
            </Button>

            <Button type="button" variant="text" size="small" onClick={fillDemoUser}>
              Use Demo Account (demo@example.com)
            </Button>

            <Typography variant="body2" textAlign="center" color="text.secondary">
              Don&apos;t have an account?{' '}
              <Link component={RouterLink} to={ROUTES.REGISTER} underline="hover">
                Register
              </Link>
            </Typography>
          </Stack>
        </CardContent>
      </Card>
    </Box>
  );
}
