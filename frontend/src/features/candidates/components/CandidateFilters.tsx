import { useEffect, useState, type FormEvent } from 'react';
import {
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

  useEffect(() => {
    setDraft(appliedFilters);
  }, [appliedFilters]);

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
  };

  const handleSubmit = (event: FormEvent) => {
    event.preventDefault();
    onSearch(draft);
  };

  return (
    <Paper sx={{ p: 2.5, mb: 3 }} elevation={1}>
      <Box component="form" onSubmit={handleSubmit}>
        <Typography variant="subtitle1" fontWeight={600} gutterBottom>
          Filter Candidates
        </Typography>

        <Grid container spacing={2} alignItems="flex-start">
          <Grid size={{ xs: 6, sm: 3, md: 2 }}>
            <TextField
              label="Min Age"
              type="number"
              size="small"
              fullWidth
              slotProps={{ htmlInput: { min: 18, max: 100 } }}
              value={draft.minAge}
              onChange={(e) => setDraft((prev) => ({ ...prev, minAge: e.target.value }))}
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
              onChange={(e) => setDraft((prev) => ({ ...prev, maxAge: e.target.value }))}
            />
          </Grid>

          <Grid size={{ xs: 12, sm: 6, md: 2 }}>
            <TextField
              select
              label="Gender"
              size="small"
              fullWidth
              value={draft.gender}
              onChange={(e) => setDraft((prev) => ({ ...prev, gender: e.target.value }))}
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
              onChange={(e) => setDraft((prev) => ({ ...prev, location: e.target.value }))}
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
              onChange={(e) => setDraft((prev) => ({ ...prev, createdFrom: e.target.value }))}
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
              onChange={(e) => setDraft((prev) => ({ ...prev, createdTo: e.target.value }))}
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
              onChange={(e) => setDraft((prev) => ({ ...prev, lastLoginFrom: e.target.value }))}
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
              onChange={(e) => setDraft((prev) => ({ ...prev, lastLoginTo: e.target.value }))}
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
            onClick={onReset}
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
