# Candidate Search Project Context

This workspace holds the **Candidate Search Engineering Assessment** project (ASP.NET Core Web API + PostgreSQL backend, React + TypeScript + Redux Toolkit / RTK Query frontend).

## Key Project Documents & Rules

- **Assessment Specification:** [docs/candidate-search-assessment.md](./docs/candidate-search-assessment.md)
- **Backend Architecture Rule (always_on):** [.agents/rules/dotnet-clean-architecture.md](./.agents/rules/dotnet-clean-architecture.md)
- **Frontend Architecture Rule (always_on):** [.agents/rules/react-typescript-rtk.md](./.agents/rules/react-typescript-rtk.md)

## Code Readability & Simplicity Guidelines

- **Keep code easy to read for a junior developer:** Prefer clear, straightforward, idiomatic code over clever abstractions or over-engineering.
- **Do not overcomplicate:** Follow the Clean Architecture and Redux Toolkit structure without introducing unnecessary indirection, wrapper layers, or overly generic patterns.
- **Add clear comments:** Document classes, public methods, and non-obvious business or query logic (e.g., why date ranges use an exclusive upper bound, why `date_of_birth` boundaries stay SQL-indexable, or how `401` responses clear auth state) so someone picking up the codebase understands *what* and *why* at a glance.
