## Main Goal:
I have tracked our ILM team in the production of single features/user stories and without AI help it takes about 2-3 days of development for a general code use case (that is frontend, backend, testing, review, demo).  I am interested in how much AI can help to reduce that time frame.  To that end, I have used my knowledge of LLM models and my toolset to produce a PR in both the 2hr and 4hr mark, to see what could be done by LLM in those time frames.  

## Features to try and accomplish:
Login page - both the very general page layout and login frontend and backend using OAuth2 with ASP.net Core Identity
Admin page-> Programs tab

## Local DB User Login to use:
User:  admin 
Password: 1

## Expectations:
Frontend
React SPA, TailwindCSS, shadcn - technology stack
Pattern folder structure around Features
Unit tests for each component testing the props/inputs/side effects of the component and the items rendered that change when those props/inputs are changed.
General Best practices for FE development and security
Backend (API)
Dotnet 9, ASP.net core MVC API, EF core - technology stack
Exception handling is used for unhandled exceptions
Result pattern used for results and expected exceptions
JWT authentication - OAuth2
Reuse what existing code 
Unit testing with xUnit and Moq