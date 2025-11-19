# GamesApi

A .NET 10 Web API project for managing game-related data and services.

## Overview

`GamesApi` provides RESTful endpoints to create, read, update, and delete game resources. It is structured to be simple to build, test, and extend.

## Prerequisites

- .NET 10 SDK (install from https://dotnet.microsoft.com/)
- Git
- Recommended: Visual Studio 2022/2023 or Visual Studio Code
- Optional: Docker (for containerized runs)

## Quickstart

1. Clone the repository:

2. Restore dependencies:

3. Build the solution:

4. Run the API (from the project folder that contains the API `.csproj`):

The API will listen on the configured ports (check console output). In development, Swagger/OpenAPI may be available at `https://localhost:{port}/swagger` if enabled.

If Swagger is enabled, use it to explore endpoints:

## Running Tests

Run unit and integration tests with:

Test projects are expected to follow a `*.Tests` naming convention and live in the `tests/` folder.

## Project Structure (conventional)

- `src/` - API and other application projects
  - `GamesApi/` - main Web API project (`Controllers`, `Models`, `Services`, `Data`)
- `tests/` - unit and integration test projects
- `docs/` - additional documentation
- `Notes.txt` - project notes

Adjust paths to match the actual repository layout.

## Configuration & Environment

- Configuration is read from `appsettings.json` and environment-specific files (`appsettings.Development.json`).
- Use environment variables to override sensitive settings (connection strings, API keys).
- Example to run with an environment variable:

## API Usage (examples)

- Base URL (example): `https://localhost:5001/api`
- Common endpoints (replace with actual ones present in `Controllers`):
  - `GET /api/games` - list games
  - `GET /api/games/{id}` - get game by id
  - `POST /api/games` - create a game
  - `PUT /api/games/{id}` - update a game
  - `DELETE /api/games/{id}` - delete a game

Example curl: curl -X GET "https://localhost:5001/api/games" -H "Accept: application/json"

## Development tips (Visual Studio)

- Open the solution file (`.sln`) in Visual Studio.
- Use Test Explorer to run and debug tests.
- The integrated terminal and Output pane show build/run logs.
- Use the NuGet Package Manager to manage dependencies.

## Code Style & Formatting

- Follow common C# conventions.
- Use `.editorconfig` if present.
- Format with: dotnet format

- Ensure the installed .NET SDK matches the target framework (`net10.0`).
- Check the `Output` pane in Visual Studio for runtime errors.

## Contributing

- Fork the repository, create a feature branch, implement changes, add/update tests, and submit a pull request.
- Provide descriptive PR titles and link any related issue numbers.

## Notes

See `Notes.txt` for additional project-specific notes.

## License

Specify a license for the project (e.g., MIT). Add a `LICENSE` file at the repo root.

## Contact

For questions or issues, open an issue in the repository or contact the maintainers listed in the repository metadata.
