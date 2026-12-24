# Dallas Weather

Reads dates from a file, fetches the weather in Dallas, TX for each one from [Open-Meteo](https://open-meteo.com/en/docs/historical-weather-api), stores the results as JSON, and shows them in a sortable table.

## Tech stack

- **Backend:** .NET 10, ASP.NET Core Web API, Polly (retries with exponential backoff)
- **Frontend:** Angular 22, TypeScript, plain CSS
- **Tests:** xUnit, NSubstitute

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org) 22.22.3+, 24.15+ or 26+
- Internet access for the first fetch. No API key is needed.

## Run the backend

From the repository root:

```powershell
dotnet run --project Weather.Api --launch-profile http
```

The API is at `http://localhost:5015/api/weather`.

## Run the UI

In a second terminal, with the backend running:

```powershell
cd Weather.UI
npm start
```

`npm start` installs any missing npm packages before it starts the server, so the first run takes longer. Open `http://localhost:4200`.

In Visual Studio, the **API + UI** launch profile starts both. It runs `npm start` too, so packages are installed the same way.

## Run the tests

```powershell
dotnet test Weather.Tests
```

## Project structure

| Project | Purpose |
| --- | --- |
| `Weather.Api` | Controller, dependency registration, settings, `dates.txt` |
| `Weather.Service` | Date parsing, Open-Meteo client, JSON storage |
| `Weather.Core` | DTOs, enums, constants, options |
| `Weather.Tests` | Unit tests for the service layer |
| `Weather.UI` | Angular app |

## Assumptions

- The location is always Dallas (32.78, -96.8). Temperatures are in °C and precipitation is in mm.
- Dates come from `Weather.Api/dates.txt`, one per line, as `02/27/2021`, `June 2, 2022` or `Jul-13-2020`. Other formats can be added in `appsettings.json`.
- Dates that don't exist, such as April 31, are listed as invalid and never corrected.
- Past weather doesn't change, so a stored date is never fetched again. Delete its file in `Weather.Api/weather-data` to refresh it.
- Failed fetches are not stored, so they are retried on the next request.
- If any of the three values is missing for a date, the whole date is reported as having no data.
