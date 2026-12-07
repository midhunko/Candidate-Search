#!/usr/bin/env bash
set -euo pipefail

REPO_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$REPO_ROOT"

echo "==> 1. Checking local configuration files..."

APPSETTINGS_EXAMPLE="$REPO_ROOT/backend/src/Presentation/CandidateSearch.API/appsettings.Development.json.example"
APPSETTINGS_TARGET="$REPO_ROOT/backend/src/Presentation/CandidateSearch.API/appsettings.Development.json"

if [ ! -f "$APPSETTINGS_TARGET" ]; then
  if command -v openssl >/dev/null 2>&1; then
    RANDOM_KEY="$(openssl rand -hex 32)"
  else
    RANDOM_KEY="$(head -c 32 /dev/urandom | od -An -tx1 | tr -d ' \n')"
  fi
  sed "s/REPLACE_WITH_AT_LEAST_32_CHAR_SECRET_KEY/$RANDOM_KEY/" "$APPSETTINGS_EXAMPLE" > "$APPSETTINGS_TARGET"
  echo "    Created appsettings.Development.json with a generated local JWT signing key."
else
  echo "    appsettings.Development.json already exists (skipping)."
fi

if [ ! -f "$REPO_ROOT/frontend/.env" ]; then
  cp "$REPO_ROOT/frontend/.env.example" "$REPO_ROOT/frontend/.env"
  echo "    Created frontend/.env from .env.example."
else
  echo "    frontend/.env already exists (skipping)."
fi

echo "==> 2. Restoring .NET tools and NuGet packages..."
(cd "$REPO_ROOT/backend" && dotnet tool restore && dotnet restore)

echo "==> 3. Installing frontend npm dependencies..."
(cd "$REPO_ROOT/frontend" && npm ci)

echo ""
echo "Setup complete!"
echo "Next steps:"
echo "  1. Start PostgreSQL:  docker compose up -d   (or ensure local PostgreSQL 16 is running on port 5432)"
echo "  2. Start Backend API: cd backend && dotnet run --project src/Presentation/CandidateSearch.API"
echo "     (Migrations and 35 seed candidates apply automatically on first startup in Development.)"
echo "  3. Start Frontend:    cd frontend && npm run dev"
echo "  4. Login at http://localhost:5173 with tester@example.com / Password@123"
