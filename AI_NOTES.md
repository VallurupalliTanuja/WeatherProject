# AI usage

I built this project with Claude Code (Claude Opus 5.6), working in small steps: I gave a requirement or a correction, it made the change and tested it, and I decided what came next.

## What the AI did

- Wrote `AGENTS.md`, the project rules it follows (`CLAUDE.md` imports it).
- Wrote the backend, the Angular UI, the service tests and these docs, on top of an existing solution scaffold.
- Ran the builds and tests, called the live Open-Meteo API, used a fake server to simulate failures, and checked the UI in a browser.

## What I decided

- The N-tier structure: DTOs, enums and constants in Core, logic in Service, thin controllers in the API.
- Unit tests for the service layer only.

I also changed its work where I wanted something simpler or different:

| First version | Changed to |
| --- | --- |
| Open-Meteo client with a query-building helper and custom error messages | URL formatted inline, failures reported as a status only |
| One-line arrow functions | Methods with braces |
| Registration in extension methods, with validated options | Everything in `Program.cs`, plain options classes |
| No retries | Polly with exponential backoff, hardcoded |
| Route and configuration section names in constants classes | Written directly on the controller and in `Program.cs` |
| Angular router for a single page | Table rendered directly in `App` |
| API call inside the table component | Separate `WeatherService` |

## Problems found along the way

- Visual Studio could not start the UI because of a `preLaunchTask` in `launch.json`. The AI traced it and switched to the project's Deploy step.

