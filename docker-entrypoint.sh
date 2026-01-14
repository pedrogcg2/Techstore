#!/bin/sh
set -e

echo "Waiting for PostgreSQL to be ready..."
until PGPASSWORD=techstoredb psql -h "postgres" -U "postgres" -d "sqldb-techstore" -c '\q' 2>/dev/null; do
  >&2 echo "PostgreSQL is unavailable - sleeping"
  sleep 2
done

echo "PostgreSQL is up - starting application (migrations will run automatically)"
cd /app
exec dotnet TechStoreView.dll
