# Lab5 Calculator

Dockerized calculator service prepared from the coursework plan in `plan.md`.

## Structure

- `CalcContracts` - shared request and response models
- `CalcServer` - ASP.NET Core calculator service
- `CalcClient` - simple console client for smoke testing
- `compose.yaml` - Docker Compose configuration
- `Відповіді на контрольні питання.docx` - готовий Word document for the lab questions

## Operations

The service supports 5 operations:

1. `add`
2. `subtract`
3. `multiply`
4. `divide`
5. `power`

## Run with Docker

Start the server:

```bash
docker compose up --build calcserver
```

The API will be available on `http://localhost:8080`.

The styled calculator UI is available on the root page:

```text
http://localhost:8080/
```

Run the test client:

```bash
docker compose --profile client up --build
```

## API examples

Check health:

```bash
curl http://localhost:8080/health
```

Calculate:

```bash
curl -X POST http://localhost:8080/api/calculate \
  -H "Content-Type: application/json" \
  -d '{"Operation":"multiply","Left":6,"Right":7}'
```

## Notes

- The coursework plan referenced `WCF`, but the Docker implementation uses `.NET 8` Web API because classic `WCF` hosting is not supported natively in Linux containers.
- The project still follows the planned client/server/contracts split and covers the calculator scenario from the plan.
