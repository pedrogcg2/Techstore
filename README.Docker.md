# TechStore Docker Setup

This project can be run using Docker Compose.

## Prerequisites

- Docker
- Docker Compose

## Running the Application

1. Build and start the containers:
```bash
docker-compose up --build
```

2. The application will be available at:
   - **TechStore App**: http://localhost:5000
   - **PostgreSQL**: localhost:5432

## Environment Variables

The following environment variables are configured in `docker-compose.yml`:

### PostgreSQL
- `POSTGRES_USER`: postgres
- `POSTGRES_PASSWORD`: techstoredb
- `POSTGRES_DB`: sqldb-techstore

### TechStore App
- `ASPNETCORE_ENVIRONMENT`: Production
- `ConnectionStrings__DefaultConnection`: Connection string to PostgreSQL

## Database Migrations

The database migrations are automatically applied when the container starts. The `docker-compose.yml` includes a command that runs `dotnet ef database update` before starting the application.

## Stopping the Application

```bash
docker-compose down
```

To remove volumes (database data):
```bash
docker-compose down -v
```

## Development

For local development without Docker, use the connection string in `appsettings.Development.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost:5432;Username=postgres;Password=techstoredb;Database=sqldb-techstore"
}
```

## Troubleshooting

If you encounter issues:

1. Check container logs:
```bash
docker-compose logs -f techstore-app
docker-compose logs -f postgres
```

2. Ensure PostgreSQL is healthy:
```bash
docker-compose ps
```

3. Rebuild containers:
```bash
docker-compose up --build --force-recreate
```
