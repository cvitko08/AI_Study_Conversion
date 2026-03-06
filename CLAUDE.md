# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Badge Release Store (BRS) — a greenfield modernization of the legacy IDS/CompanyBadgeStore system. Replaces .NET Framework MVC + jQuery with a .NET 9 API + React 19 SPA architecture. Both new projects share a single "BadgeRelease" SQL Server database with legacy tables.

## Repository Layout

- **BRS_API/** — .NET 9 Web API (RESTful, JWT auth, EF Core 9, ASP.NET Core Identity)
- **BRS_UX/** — React 19 + TypeScript SPA (Vite, TailwindCSS, shadcn/ui, React Router 7)
- **../IDS/** — Legacy codebase (.NET Framework MVC, jQuery, jqGrid, stored procedures). Reference for migration — reuse code where possible.

## Development Rules (from .agents/rules/)
For BRS_API, use the ./BRS_API/CLAUDE.md file
For BRS_UX, use the ./BRS_UX/CLAUDE.md file

## Legacy Reference (IDS/CompanyBadgeStore)

The legacy app uses MVC controllers with AJAX JSON endpoints, jQuery + jqGrid, and stored procedures. See `IDS/CompanyBadgeStore/Ids.BadgeRelease.Site/PAGE_MAP.md` for a complete route/controller map. Key controllers: Home, Admin, User, Customer, Order, Program, Production, Report.

Database migrations for the legacy system use the BadgeStoreDbVersion WPF tool with ScriptList.xml.
