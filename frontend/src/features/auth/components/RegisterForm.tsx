import { zodResolver } from '@hookform/resolvers/zod';
import {
  Alert,
  Box,
  Button,
  Card,
  CardContent,
  CircularProgress,
  Grid2 as Grid,
  Link,
  MenuItem,
  Stack,
  TextField,
  Typography,
} from '@mui/material';
import { useForm } from 'react-hook-form';
import { Link as RouterLink, useNavigate } from 'react-router-dom';
import { EDUCATION_OPTIONS, GENDER_OPTIONS } from '../../../config/constants';
import { ROUTES } from '../../../config/routes';
import { getApiErrorMessage } from '../../../utils/errorParser';
import { useRegisterMutation } from '../api/authApi';
import { registerSchema, type RegisterFormValues } from '../schemas/auth.schemas';

export function RegisterForm() {
  const navigate = useNavigate();
  const [registerCandidate, { isLoading, error }] = useRegisterMutation();

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<RegisterFormValues>({
    resolver: zodResolver(registerSchema),
    mode: 'onChange',
    defaultValues: {
      email: '',
      password: '',
      name: '',
      age: '',
      gender: '',
      location: '',
      education: '',
    },
  });

  const onSubmit = async (values: RegisterFormValues) => {
    try {
      const response = await registerCandidate({
        email: values.email,
        password: values.password,
        name: values.name || undefined,
        age: typeof values.age === 'number' ? values.age : undefined,
        gender: values.gender || undefined,
        location: values.location || undefined,
        education: values.education || undefined,
      }).unwrap();

      navigate(ROUTES.LOGIN, {
        replace: true,
        state: { registeredEmail: response.email },
      });
    } catch {
      // Handled via RTK Query `error` state.
    }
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
      <Card sx={{ width: '100%', maxWidth: 500 }} elevation={3}>
        <CardContent sx={{ p: 3 }}>
          <Stack spacing={1.75} component="form" onSubmit={handleSubmit(onSubmit)} noValidate>
            <Box>
              <Typography variant="h5" fontWeight={700} gutterBottom>
                Create Candidate Account
              </Typography>
              <Typography variant="body2" color="text.secondary">
                Email and password are required. Profile details help others discover you.
              </Typography>
            </Box>

            {error && (
              <Alert severity="error">{getApiErrorMessage(error, 'Registration failed.')}</Alert>
            )}

            <TextField
              label="Email *"
              type="email"
              size="small"
              fullWidth
              error={Boolean(errors.email)}
              helperText={errors.email?.message}
              {...register('email')}
            />

            <TextField
              label="Password *"
              type="password"
              size="small"
              fullWidth
              error={Boolean(errors.password)}
              helperText={
                errors.password?.message ||
                'At least 8 chars with uppercase, lowercase, number, and symbol'
              }
              {...register('password')}
            />

            <Grid container spacing={1.5}>
              <Grid size={{ xs: 12, sm: 6 }}>
                <TextField
                  label="Full Name"
                  size="small"
                  fullWidth
                  error={Boolean(errors.name)}
                  helperText={errors.name?.message}
                  {...register('name')}
                />
              </Grid>
              <Grid size={{ xs: 12, sm: 6 }}>
                <TextField
                  label="Age"
                  type="number"
                  size="small"
                  fullWidth
                  error={Boolean(errors.age)}
                  helperText={errors.age?.message}
                  {...register('age')}
                />
              </Grid>
              <Grid size={{ xs: 12, sm: 6 }}>
                <TextField
                  select
                  label="Gender"
                  size="small"
                  fullWidth
                  defaultValue=""
                  {...register('gender')}
                >
                  <MenuItem value="">Prefer not to say</MenuItem>
                  {GENDER_OPTIONS.map((g) => (
                    <MenuItem key={g} value={g}>
                      {g}
                    </MenuItem>
                  ))}
                </TextField>
              </Grid>
              <Grid size={{ xs: 12, sm: 6 }}>
                <TextField
                  select
                  label="Education"
                  size="small"
                  fullWidth
                  defaultValue=""
                  {...register('education')}
                >
                  <MenuItem value="">Select education</MenuItem>
                  {EDUCATION_OPTIONS.map((edu) => (
                    <MenuItem key={edu} value={edu}>
                      {edu}
                    </MenuItem>
                  ))}
                </TextField>
              </Grid>
            </Grid>

            <TextField
              label="Location"
              placeholder="e.g., Kochi"
              size="small"
              fullWidth
              error={Boolean(errors.location)}
              helperText={errors.location?.message}
              {...register('location')}
            />

            <Button
              type="submit"
              variant="contained"
              size="medium"
              fullWidth
              disabled={isLoading}
            >
              {isLoading ? <CircularProgress size={24} color="inherit" /> : 'Register'}
            </Button>

            <Typography variant="body2" textAlign="center" color="text.secondary">
              Already have an account?{' '}
              <Link component={RouterLink} to={ROUTES.LOGIN} underline="hover">
                Sign in
              </Link>
            </Typography>
          </Stack>
        </CardContent>
      </Card>
    </Box>
  );
}
