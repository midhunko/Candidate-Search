import type { ReactNode } from 'react';
import { AppBar, Box, Button, Container, Toolbar, Typography } from '@mui/material';
import LogoutIcon from '@mui/icons-material/Logout';
import PeopleSearchIcon from '@mui/icons-material/PersonSearch';

interface AppLayoutProps {
  title?: string;
  isAuthenticated?: boolean;
  onLogout?: () => void;
  children: ReactNode;
}

export function AppLayout({
  title = 'Candidate Search',
  isAuthenticated = false,
  onLogout,
  children,
}: AppLayoutProps) {
  return (
    <Box sx={{ minHeight: '100vh', bgcolor: 'grey.50', display: 'flex', flexDirection: 'column' }}>
      <AppBar position="static" elevation={1}>
        <Toolbar>
          <PeopleSearchIcon sx={{ mr: 1.5 }} />
          <Typography variant="h6" component="div" sx={{ flexGrow: 1, fontWeight: 600 }}>
            {title}
          </Typography>
          {isAuthenticated && onLogout && (
            <Button
              color="inherit"
              startIcon={<LogoutIcon />}
              onClick={onLogout}
            >
              Logout
            </Button>
          )}
        </Toolbar>
      </AppBar>

      <Container maxWidth="xl" sx={{ py: 3, flexGrow: 1 }}>
        {children}
      </Container>
    </Box>
  );
}
