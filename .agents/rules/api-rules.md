---
trigger: model_decision
description: API code styles and standards
---

# Project: BRS_Razor
Greenfield .NET 9 Razor page application replacing the IDS/CompanyBadgeStore (currently .NET Framework WebForms + jQuery)

## Code Style
All API code should be put in the BRS_API folder
.NET Core 9 is the target runtime
Entity Framework Core is used for data access.
The API is RESTful (not GraphQL)
Re-use as much code from the IDS/CompanyBadgeStore/ folder as possible.
JWT tokens secure the API — sent via Authorization: Bearer header with CORS enabled
Reuse as many dotnet 8 framework projects as possible, and keep naming convention where possible.  If the files need to be updated keep them in the same project structure and just up date the files.  Legacy code can be moved over to the new folder
Controllers own request→entity and entity→response mapping
Result pattern for expected errors and return values, see @docs/result-pattern.md
Global exception handler for unexpected failures
Use xUnit and Moq for unit tests, along with Moq.EntityFrameworkCore for service unit tests