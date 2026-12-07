---
trigger: always_on
description: Enforce Feature-Based React + TypeScript architecture using Redux Toolkit and RTK Query.
---

# React + TypeScript + Redux Toolkit Architecture Standard

Follow this feature-based folder layout, Redux Toolkit / RTK Query separation, and strict dependency boundary rules for all frontend development.

## 1. Folder Structure

```text
src/
├── app/                      # Composition root: store, typed hooks, router, providers
│   ├── providers/            # Redux Provider, UI ThemeProvider, AuthProvider
│   ├── router/               # Route definitions, lazy imports, auth guards
│   ├── store.ts              # configureStore combining baseApi + feature slices
│   ├── hooks.ts              # Pre-typed useAppDispatch & useAppSelector
│   └── uiSlice.ts            # Global app UI state (sidebar, theme mode, notifications)
├── assets/                   # Static images, fonts, icons
├── components/               # Domain-agnostic shared UI primitives
│   ├── ui/                   # Wrapped base UI components (DataTable, Modal, FormInputs)
│   └── layouts/              # AppShell, DashboardLayout, PageHeader
├── config/                   # Validated env variables, app constants, route paths
├── features/                 # Self-contained vertical business slices
│   ├── auth/
│   │   ├── api/              # authApi.ts (injectEndpoints: login, refresh, me)
│   │   ├── components/       # LoginForm, PermissionGate
│   │   ├── hooks/            # useAuth, usePermissions
│   │   ├── schemas/          # Zod / Yup validation schemas
│   │   ├── store/            # authSlice.ts (token, user profile, session status)
│   │   ├── types/            # LoginRequestDto, AuthUser
│   │   └── index.ts          # Public barrel export (strict feature boundary)
│   └── <feature>/            # e.g., products/
│       ├── api/              # <feature>Api.ts (injectEndpoints + cache tags)
│       ├── components/       # Feature-specific tables, forms, filters
│       ├── schemas/          # Form validation schemas
│       ├── store/            # <feature>Slice.ts (filters, pagination, selectedIds)
│       ├── types/            # Feature DTOs, domain models, query params
│       └── index.ts          # Public API of the feature
├── hooks/                    # Generic reusable hooks (useDebounce, useDisclosure)
├── lib/                      # Base RTK Query API, custom baseQuery, auth SDK wrappers
│   └── baseApi.ts            # Root createApi instance + global tagTypes
├── types/                    # Shared global TypeScript contracts (ApiResponse, PaginatedResult)
├── utils/                    # Pure helper functions (formatters, DTO mappers)
└── pages/                    # Thin route entry points composing features into layouts
    └── <feature>/
        └── <Feature>Page.tsx
```

## 2. Dependency Direction Rules

Enforce strict unidirectional imports across layers:

- **Shared Core (`components/`, `hooks/`, `utils/`, `lib/`, `types/`, `config/`):** Zero imports from `features/`, `pages/`, or `app/`.
- **`features/*`:** May import from Shared Core, **never** from `pages/`, `app/`, or another feature's internal subfolders. Cross-feature usage must go through a feature's public `index.ts` or be composed at the `pages/` level.
- **`pages/`:** Imports only from `features/*` (via each feature's `index.ts`) and `components/layouts/`.
- **`app/`:** Top-level orchestrator that imports `pages/`, `features/`, and `lib/` to bootstrap the application.

## 3. Redux Toolkit & RTK Query Guidelines

1. **Single Root API (`lib/baseApi.ts`):** Maintain one root `createApi` instance with a custom `baseQuery` (injecting auth headers, handling `401` refresh/logout, and normalizing backend `ProblemDetails` errors) and centralized `tagTypes`. Each feature registers its endpoints via `baseApi.injectEndpoints(...)` inside `features/<feature>/api/`.
2. **Separate Server State from Client State:**
   - **RTK Query (`api/`):** Owns all API fetching, pagination, caching, and tag-based invalidation (`providesTags` / `invalidatesTags`). Never duplicate RTK Query response data inside a `createSlice`.
   - **RTK Slices (`store/`):** Owns synchronous UI state only (active filters, sort order, page index, selected row IDs, modal/drawer open states).
3. **Typed Store Hooks & Selectors:** Always use `useAppDispatch` and `useAppSelector` from `src/app/hooks.ts` instead of raw `react-redux` hooks. Co-locate memoized selectors (`createSelector`) inside each `*Slice.ts`.
4. **Keep Pages Thin:** `pages/` must never execute raw `fetch`/`axios` calls or manage complex business state. Read route/URL params, render the page layout, and mount exported feature components.
5. **Enforce Feature Barrels:** Export only public components, generated RTK Query hooks, slice actions/selectors, and public types from `features/<feature>/index.ts`.
