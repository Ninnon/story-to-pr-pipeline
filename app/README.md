# Sample task board app

Minimal Angular 19 (standalone) front end and ASP.NET Core 8 Web API used as the pipeline demo target.

## Run locally

```bash
# API
cd api && dotnet run --launch-profile http

# Web (separate terminal)
cd web && npm start
```

Open http://localhost:4200. The API listens on http://localhost:5250.

## Tests

```bash
cd api.tests && dotnet test
cd web && npm test -- --watch=false --browsers=ChromeHeadless
```