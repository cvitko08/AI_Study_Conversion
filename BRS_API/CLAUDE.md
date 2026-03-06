# Project: BRS_Razor
Greenfield .NET 9 Razor page application replacing the IDS/CompanyBadgeStore (currently .NET Framework WebForms + jQuery)

## Project context
Code Standards: @/.agents/rules/api-standards.md

## Build & Run Commands
```bash
dotnet build BRS_API              # Build
dotnet run --project BRS_API      # Run (http://localhost:5263, https://localhost:7006)
dotnet test BRS_API.Tests         # Unit tests (xUnit + Moq)
```