import {
  Alert,
  Box,
  Button,
  Chip,
  CircularProgress,
  LinearProgress,
  MenuItem,
  Paper,
  Stack,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  TableSortLabel,
  TextField,
  Typography,
} from '@mui/material';
import ChevronLeftIcon from '@mui/icons-material/ChevronLeft';
import ChevronRightIcon from '@mui/icons-material/ChevronRight';
import SearchOffIcon from '@mui/icons-material/SearchOff';
import type { SerializedError } from '@reduxjs/toolkit';
import type { FetchBaseQueryError } from '@reduxjs/toolkit/query';
import { PAGE_SIZE_OPTIONS, SORT_FIELD_OPTIONS } from '../../../config/constants';
import type { PaginatedResult } from '../../../types/api';
import { getApiErrorMessage } from '../../../utils/errorParser';
import type { Candidate, SortByField, SortOrder } from '../types/candidate.types';

interface CandidateResultsTableProps {
  data?: PaginatedResult<Candidate>;
  isLoading: boolean;
  isFetching: boolean;
  error?: FetchBaseQueryError | SerializedError;
  page: number;
  pageSize: number;
  sortBy: SortByField;
  sortOrder: SortOrder;
  onPageChange: (nextPage: number) => void;
  onPageSizeChange: (nextSize: number) => void;
  onSortChange: (sortBy: SortByField, sortOrder: SortOrder) => void;
  onRetry: () => void;
  onResetFilters: () => void;
}

export function CandidateResultsTable({
  data,
  isLoading,
  isFetching,
  error,
  page,
  pageSize,
  sortBy,
  sortOrder,
  onPageChange,
  onPageSizeChange,
  onSortChange,
  onRetry,
  onResetFilters,
}: CandidateResultsTableProps) {
  const totalCount = data?.totalCount ?? 0;
  const totalPages = Math.max(1, Math.ceil(totalCount / pageSize));
  const items = data?.items ?? [];

  const handleHeaderSort = (field: SortByField) => {
    const isSameField = sortBy === field;
    const nextOrder: SortOrder = isSameField && sortOrder === 'desc' ? 'asc' : 'desc';
    onSortChange(field, nextOrder);
  };

  if (error) {
    return (
      <Alert
        severity="error"
        action={
          <Button color="inherit" size="small" onClick={onRetry}>
            Retry
          </Button>
        }
      >
        {getApiErrorMessage(error, 'Failed to load candidates.')}
      </Alert>
    );
  }

  return (
    <Paper elevation={1} sx={{ overflow: 'hidden' }}>
      {/* Top summary and explicit sort controls */}
      <Stack
        direction={{ xs: 'column', sm: 'row' }}
        justifyContent="space-between"
        alignItems={{ xs: 'flex-start', sm: 'center' }}
        spacing={2}
        sx={{ p: 2, borderBottom: 1, borderColor: 'divider' }}
      >
        <Typography variant="subtitle1" fontWeight={600}>
          {isLoading ? 'Loading candidates...' : `${totalCount} candidate${totalCount === 1 ? '' : 's'} found`}
        </Typography>

        <Stack
          direction="row"
          spacing={1.5}
          alignItems="center"
          flexWrap="wrap"
          useFlexGap
          sx={{ width: { xs: '100%', sm: 'auto' } }}
        >
          <TextField
            select
            label="Sort By"
            size="small"
            sx={{ minWidth: { xs: 'calc(50% - 6px)', sm: 150 } }}
            value={sortBy}
            onChange={(e) => onSortChange(e.target.value as SortByField, sortOrder)}
          >
            {SORT_FIELD_OPTIONS.map((option) => (
              <MenuItem key={option.value} value={option.value}>
                {option.label}
              </MenuItem>
            ))}
          </TextField>

          <TextField
            select
            label="Order"
            size="small"
            sx={{ minWidth: { xs: 'calc(50% - 6px)', sm: 120 } }}
            value={sortOrder}
            onChange={(e) => onSortChange(sortBy, e.target.value as SortOrder)}
          >
            <MenuItem value="desc">Descending</MenuItem>
            <MenuItem value="asc">Ascending</MenuItem>
          </TextField>
        </Stack>
      </Stack>

      {isFetching && <LinearProgress />}

      {isLoading ? (
        <Box sx={{ py: 8, display: 'flex', justifyContent: 'center' }}>
          <CircularProgress />
        </Box>
      ) : items.length === 0 ? (
        <Box sx={{ py: 8, px: 2, textAlign: 'center' }}>
          <SearchOffIcon sx={{ fontSize: 48, color: 'text.disabled', mb: 1 }} />
          <Typography variant="h6" gutterBottom>
            No candidates match your filters
          </Typography>
          <Typography variant="body2" color="text.secondary" sx={{ mb: 2 }}>
            Try widening your age range, clearing location, or resetting your filters.
          </Typography>
          <Button variant="outlined" onClick={onResetFilters}>
            Reset Filters
          </Button>
        </Box>
      ) : (
        <TableContainer>
          <Table size="small">
            <TableHead>
              <TableRow sx={{ bgcolor: 'grey.50', '& th': { whiteSpace: 'nowrap', py: 1.5 } }}>
                <TableCell sx={{ fontWeight: 600 }}>Name</TableCell>
                <TableCell sx={{ fontWeight: 600 }}>
                  <TableSortLabel
                    active={sortBy === 'age'}
                    direction={sortBy === 'age' ? sortOrder : 'desc'}
                    onClick={() => handleHeaderSort('age')}
                  >
                    Age
                  </TableSortLabel>
                </TableCell>
                <TableCell sx={{ fontWeight: 600 }}>Gender</TableCell>
                <TableCell sx={{ fontWeight: 600 }}>Education</TableCell>
                <TableCell sx={{ fontWeight: 600 }}>Location</TableCell>
                <TableCell sx={{ fontWeight: 600 }}>
                  <TableSortLabel
                    active={sortBy === 'createdAt'}
                    direction={sortBy === 'createdAt' ? sortOrder : 'desc'}
                    onClick={() => handleHeaderSort('createdAt')}
                  >
                    Created Date
                  </TableSortLabel>
                </TableCell>
                <TableCell sx={{ fontWeight: 600 }}>
                  <TableSortLabel
                    active={sortBy === 'lastLoginAt'}
                    direction={sortBy === 'lastLoginAt' ? sortOrder : 'desc'}
                    onClick={() => handleHeaderSort('lastLoginAt')}
                  >
                    Last Login
                  </TableSortLabel>
                </TableCell>
              </TableRow>
            </TableHead>
            <TableBody>
              {items.map((candidate) => (
                <TableRow
                  key={candidate.id}
                  hover
                  sx={{ '& td': { whiteSpace: 'nowrap', py: 1.25 } }}
                >
                  <TableCell sx={{ fontWeight: 500 }}>{candidate.name}</TableCell>
                  <TableCell>{candidate.age ?? '—'}</TableCell>
                  <TableCell>{candidate.gender ?? '—'}</TableCell>
                  <TableCell>
                    {candidate.education ? (
                      <Chip label={candidate.education} size="small" variant="outlined" />
                    ) : (
                      '—'
                    )}
                  </TableCell>
                  <TableCell>{candidate.location ?? '—'}</TableCell>
                  <TableCell>{candidate.createdAt}</TableCell>
                  <TableCell>{candidate.lastLoginAt ?? 'Never'}</TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        </TableContainer>
      )}

      {/* Pagination controls disabled cleanly at page boundaries */}
      <Stack
        direction={{ xs: 'column', sm: 'row' }}
        justifyContent="space-between"
        alignItems="center"
        spacing={2}
        sx={{ p: 2, borderTop: 1, borderColor: 'divider' }}
      >
        <Stack direction="row" spacing={1} alignItems="center">
          <Typography variant="body2" color="text.secondary">
            Rows per page:
          </Typography>
          <TextField
            select
            size="small"
            value={pageSize}
            onChange={(e) => onPageSizeChange(Number(e.target.value))}
            slotProps={{ select: { inputProps: { 'aria-label': 'Rows per page' } } }}
            sx={{ width: 80 }}
          >
            {PAGE_SIZE_OPTIONS.map((size) => (
              <MenuItem key={size} value={size}>
                {size}
              </MenuItem>
            ))}
          </TextField>
        </Stack>

        <Stack direction="row" spacing={1.5} alignItems="center">
          <Typography variant="body2" color="text.secondary">
            Page {page} of {totalPages}
          </Typography>
          <Button
            variant="outlined"
            size="small"
            startIcon={<ChevronLeftIcon />}
            disabled={page <= 1 || isFetching}
            onClick={() => onPageChange(page - 1)}
          >
            Previous
          </Button>
          <Button
            variant="outlined"
            size="small"
            endIcon={<ChevronRightIcon />}
            disabled={page >= totalPages || isFetching}
            onClick={() => onPageChange(page + 1)}
          >
            Next
          </Button>
        </Stack>
      </Stack>
    </Paper>
  );
}
