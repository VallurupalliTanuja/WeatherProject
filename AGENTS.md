# Weather Project

.NET 10 Web API that reads dates from a file, fetches Dallas, TX weather for each one from Open-Meteo, stores the results as JSON, and serves them at `GET /api/weather`. An Angular 22 app, `Weather.UI`, shows them in a table.

## Scope

- Backend: `Weather.Api`, `Weather.Service`, `Weather.Core`.
- Frontend: `Weather.UI`.
- `Weather.Tests` holds unit tests for `Weather.Service` only.

## Architecture

N-tier. References go one way: `Weather.Api` → `Weather.Service` → `Weather.Core` (`Weather.Api` also references `Weather.Core`).

| Project | Contains | Must not contain |
| --- | --- | --- |
| `Weather.Core` | Enums, constants, DTOs, options classes | Logic, I/O, references to other projects |
| `Weather.Service` | All business logic: date parsing, Open-Meteo client, JSON storage, orchestration, and their interfaces | Controllers, HTTP response types, service registration |
| `Weather.Api` | Controllers, service registration, `appsettings.json`, `dates.txt` | Business logic, file access, calls to Open-Meteo |

Controllers call one service method and return its result.

## Code rules

- One type per file (class, record, interface or enum), with the file named after it.
- Follow SOLID. Give parsing, fetching, storage and orchestration a class each, and inject dependencies through interfaces.
- No hardcoded strings in logic, controllers or `Program.cs`:
  - `appsettings.json`, bound to typed options: values that can change, such as the base URL, coordinates, timezone, file paths and accepted date formats.
  - Static constants classes in `Weather.Core`: fixed values, such as Open-Meteo daily field names and log templates.
  - Exceptions: controllers write their route directly in `[Route]`, `Program.cs` names configuration sections directly, and `OpenMeteoClient` formats its request URL inline with an interpolated string.
- Register every service and options class directly in `Program.cs`. 
- Keep it simple. Report failures with a status only.
- Use enums for fixed sets of values, such as the status of a result. Serialize them as strings.
- Keep comments rare and short. Explain why, never what. No XML doc blocks that restate a name.
- Use async for all I/O and pass `CancellationToken` through.

## Requirements

### 1. Read dates

`Weather.Api/dates.txt` holds one date per line. The required dates are:

```text
02/27/2021
June 2, 2022
Jul-13-2020
April 31, 2022
```

- Parse every format to ISO `yyyy-MM-dd`, using exact formats and the invariant culture.
- `April 31, 2022` is invalid on purpose. Do not correct it or roll it over to May 1.
- An invalid date is listed in the response and never stops the other dates.

### 2. Fetch weather

`GET https://archive-api.open-meteo.com/v1/archive` ([docs](https://open-meteo.com/en/docs/historical-weather-api)), no API key:

```text
?latitude=32.78&longitude=-96.8&start_date=2021-02-27&end_date=2021-02-27&daily=temperature_2m_max,temperature_2m_min,precipitation_sum&timezone=auto
```

- Longitude is **-96.8**. Without the minus sign the request succeeds but returns weather for the wrong place.
- `daily` holds parallel arrays: `time`, `temperature_2m_max`, `temperature_2m_min`, `precipitation_sum`. Units are °C and mm.
- Dates outside the archive's range (it starts at 1940-01-01) return HTTP 400 with `{"error": true, "reason": "..."}`.
- Handle network failures, timeouts, non-success responses, and missing, empty or null daily values. Each becomes a status on that date's result, and the other dates still load.
- A Polly pipeline retries temporary failures (network errors, timeouts, HTTP 408, 429 and 5xx) with exponential backoff. Its values are hardcoded in `Program.cs` on purpose, not configured.

### 3. Store results

- Save each successful result to `weather-data/{yyyy-MM-dd}.json`.
- If the file for a date exists, read it instead of calling the API.
- Never store failures, so they are retried on the next request.
- Relative paths resolve against the working directory, which is the `Weather.Api` folder under `dotnet run` and Visual Studio.

### 4. Endpoint

`GET /api/weather` returns 200 with:

- `results`: one entry per valid date with the ISO date, min temperature, max temperature, precipitation and status (`Success`, `NoData`, `ApiError` or `NetworkError`). Weather values are null when the fetch failed.
- `invalidDates`: the original text of each invalid line.

### 5. UI

- It is a single page: `App` renders `WeatherTable` directly, with no router.
- `WeatherService` (in `services`) makes the `/api/weather` call with `httpResource`. Components never call the API directly.
- `WeatherTable` gets its data from `WeatherService` and lists date, min temperature, max temperature and precipitation.
- Show a loading state, and a clear error with a retry button when the call fails.
- Clicking a column header sorts by it. Dates that failed show their status in place of values and always sort last.
- Interfaces and enums go in `models`, and URLs, column labels and status labels in `constants`.
- Visual Studio starts the UI through the project's Deploy step (`Deploy.0` in `Weather.sln`), which runs `npm start`. Do not add `preLaunchTask` to `launch.json`: it skips that step and fails with error 0x80070057.
- The dev server proxies `/api` to `http://localhost:5015` (`proxy.conf.json`), so the API needs no CORS setup. The API skips its HTTPS redirect in development because the redirect would break that proxy.

## Commands

Build the API project, not `Weather.sln`, which also includes the Angular project.

```powershell
dotnet build Weather.Api
dotnet run --project Weather.Api --launch-profile http
dotnet test Weather.Tests
```

From `Weather.UI`, with the API running:

```powershell
npm start
npm run build
npm test
```

The `http` profile serves `http://localhost:5015/api/weather`. The UI runs at `http://localhost:4200`.

## Done when

- The build has no warnings or errors.
- `GET /api/weather` returns one result per valid date in `dates.txt` and lists the rest, such as `April 31, 2022`, as invalid.
- `weather-data` holds one file per successful date, such as `2021-02-27.json`.
- A second request makes no calls to Open-Meteo.

## Commits

One-line messages, with no body and no `Co-Authored-By` line.
