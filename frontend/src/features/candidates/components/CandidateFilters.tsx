import { useEffect, useState, type FormEvent } from 'react';
import {
  Alert,
  Box,
  Button,
  Checkbox,
  FormControlLabel,
  FormGroup,
  FormLabel,
  Grid2 as Grid,
  MenuItem,
  Paper,
  Stack,
  TextField,
  Typography,
} from '@mui/material';
import RestartAltIcon from '@mui/icons-material/RestartAlt';
import SearchIcon from '@mui/icons-material/Search';
import { EDUCATION_OPTIONS, GENDER_OPTIONS } from '../../../config/constants';
import { DEFAULT_CANDIDATE_FILTERS } from '../store/candidatesSlice';
import type { CandidateFilterValues } from '../types/candidate.types';

interface CandidateFiltersProps {
  appliedFilters: CandidateFilterValues;
  isLoading: boolean;
  onSearch: (filters: CandidateFilterValues) => void;
  onReset: () => void;
}

export function CandidateFilters({
  appliedFilters,
  isLoading,
  onSearch,
  onReset,
}: CandidateFiltersProps) {
  // Keep draft inputs local so users can adjust multiple fields before clicking Search.
  const [draft, setDraft] = useState<CandidateFilterValues>(appliedFilters);
  const [validationError, setValidationError] = useState<string | null>(null);

  useEffect(() => {
    setDraft(appliedFilters);
    setValidationError(null);
  }, [appliedFilters]);

  const updateDraft = (patch: Partial<CandidateFilterValues>) => {
    setDraft((prev) => ({ ...prev, ...patch }));
    if (validationError) {
      setValidationError(null);
    }
  };

  const handleEducationToggle = (education: string) => {
    setDraft((prev) => {
      const exists = prev.education.includes(education);
      return {
        ...prev,
        education: exists
          ? prev.education.filter((item) => item !== education)
          : [...prev.education, education],
      };
    });
    if (validationError) {
      setValidationError(null);
    }
  };

  const handleSubmit = (event: FormEvent) => {
    event.preventDefault();

    const minAge = draft.minAge.trim() ? Number(draft.minAge) : null;
    const maxAge = draft.maxAge.trim() ? Number(draft.maxAge) : null;

    if (minAge !== null && (minAge < 18 || minAge > 100)) {
      setValidationError('Min Age must be between 18 and 100.');
      return;
    }

    if (maxAge !== null && (maxAge < 18 || maxAge > 100)) {
      setValidationError('Max Age must be between 18 and 100.');
      return;
    }

    if (minAge !== null && maxAge !== null && minAge > maxAge) {
      setValidationError('Min Age cannot be greater than Max Age.');
      return;
    }

    if (draft.createdFrom && draft.createdTo && draft.createdFrom > draft.createdTo) {
      setValidationError('Created From date cannot be after Created To date.');
      return;
    }

    if (draft.lastLoginFrom && draft.lastLoginTo && draft.lastLoginFrom > draft.lastLoginTo) {
      setValidationError('Last Login From date cannot be after Last Login To date.');
      return;
    }

    setValidationError(null);
    onSearch(draft);
  };

  const handleResetClick = () => {
    setDraft(DEFAULT_CANDIDATE_FILTERS);
    setValidationError(null);
    onReset();
  };

  return (
    <Paper sx={{ p: { xs: 2, sm: 2.5 }, mb: 3 }} elevation={1}>
      <Box component="form" onSubmit={handleSubmit} noValidate>
        <Typography variant="subtitle1" fontWeight={600} gutterBottom>
          Filter Candidates
        </Typography>

        {validationError && (
          <Alert severity="warning" sx={{ mb: 2 }} onClose={() => setValidationError(null)}>
            {validationError}
          </Alert>
        )}

        <Grid container spacing={2} alignItems="flex-start">
          <Grid size={{ xs: 6, sm: 3, md: 2 }}>
            <TextField
              label="Min Age"
              type="number"
              size="small"
              fullWidth
              slotProps={{ htmlInput: { min: 18, max: 100 } }}
              value={draft.minAge}
              onChange={(e) => updateDraft({ minAge: e.target.value })}
            />
          </Grid>

          <Grid size={{ xs: 6, sm: 3, md: 2 }}>
            <TextField
              label="Max Age"
              type="number"
              size="small"
              fullWidth
              slotProps={{ htmlInput: { min: 18, max: 100 } }}
              value={draft.maxAge}
              onChange={(e) => updateDraft({ maxAge: e.target.value })}
            />
          </Grid>

          <Grid size={{ xs: 12, sm: 6, md: 2 }}>
            <TextField
              select
              label="Gender"
              size="small"
              fullWidth
              value={draft.gender}
              onChange={(e) => updateDraft({ gender: e.target.value })}
            >
              <MenuItem value="">All</MenuItem>
              {GENDER_OPTIONS.map((gender) => (
                <MenuItem key={gender} value={gender}>
                  {gender}
                </MenuItem>
              ))}
            </TextField>
          </Grid>

          <Grid size={{ xs: 12, sm: 6, md: 3 }}>
            <TextField
              label="Location"
              placeholder="e.g., Kochi"
              size="small"
              fullWidth
              value={draft.location}
              onChange={(e) => updateDraft({ location: e.target.value })}
            />
          </Grid>

          <Grid size={{ xs: 6, sm: 3, md: 1.5 }}>
            <TextField
              label="Created From"
              type="date"
              size="small"
              fullWidth
              slotProps={{ inputLabel: { shrink: true } }}
              value={draft.createdFrom}
              onChange={(e) => updateDraft({ createdFrom: e.target.value })}
            />
          </Grid>

          <Grid size={{ xs: 6, sm: 3, md: 1.5 }}>
            <TextField
              label="Created To"
              type="date"
              size="small"
              fullWidth
              slotProps={{ inputLabel: { shrink: true } }}
              value={draft.createdTo}
              onChange={(e) => updateDraft({ createdTo: e.target.value })}
            />
          </Grid>

          <Grid size={{ xs: 6, sm: 3, md: 2 }}>
            <TextField
              label="Last Login From"
              type="date"
              size="small"
              fullWidth
              slotProps={{ inputLabel: { shrink: true } }}
              value={draft.lastLoginFrom}
              onChange={(e) => updateDraft({ lastLoginFrom: e.target.value })}
            />
          </Grid>

          <Grid size={{ xs: 6, sm: 3, md: 2 }}>
            <TextField
              label="Last Login To"
              type="date"
              size="small"
              fullWidth
              slotProps={{ inputLabel: { shrink: true } }}
              value={draft.lastLoginTo}
              onChange={(e) => updateDraft({ lastLoginTo: e.target.value })}
            />
          </Grid>

          <Grid size={{ xs: 12, md: 8 }}>
            <FormLabel component="legend" sx={{ fontSize: '0.8rem', mb: 0.25 }}>
              Education (multi-select)
            </FormLabel>
            <FormGroup row>
              {EDUCATION_OPTIONS.map((edu) => (
                <FormControlLabel
                  key={edu}
                  control={
                    <Checkbox
                      size="small"
                      checked={draft.education.includes(edu)}
                      onChange={() => handleEducationToggle(edu)}
                    />
                  }
                  label={edu}
                />
              ))}
            </FormGroup>
          </Grid>
        </Grid>

        <Stack direction="row" spacing={1.5} justifyContent="flex-end" sx={{ mt: 2 }}>
          <Button
            type="button"
            variant="outlined"
            startIcon={<RestartAltIcon />}
            onClick={handleResetClick}
            disabled={isLoading}
          >
            Reset
          </Button>
          <Button
            type="submit"
            variant="contained"
            startIcon={<SearchIcon />}
            disabled={isLoading}
          >
            Search
          </Button>
        </Stack>
      </Box>
    </Paper>
  );
}
