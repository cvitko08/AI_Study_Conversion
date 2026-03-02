---
trigger: model_decision
description: React / UX code styles and standards for frontend
---

# Project: BRS_Razor
Greenfield React/Shadcn/TailwindCss SPA replacing the IDS/CompanyBadgeStore views(currently .NET Framework WebForms + jQuery)

## Code Style
JWT stored in localStorage and sent via headers — not cookies — so CSRF is not a threat surface
Testing will use Vitest + React Testing Library for frontend
Use the shadcn component library
There should be no page folder, all pages are just components, some are aggregate components and some aren't


# Structure
```
BadgeReleaseStore_UI/                    (React + Tailwind)
└── src/
    ├── customers/
    │   ├── CustomerList.tsx
    │   ├── CustomerDetail.tsx
    │   ├── CustomerForm.tsx
    │   └── customers.api.ts
    ├── badges/
    │   ├── BadgeList.tsx
    │   ├── BadgeDetail.tsx
    │   └── badges.api.ts
    ├── orders/
    │   ├── OrderList.tsx
    │   ├── OrderForm.tsx
    │   └── orders.api.ts
    ├── auth/
    │   ├── LoginForm.tsx
    │   └── auth.api.ts
    └── shared/
        ├── components/
        │   ├── Button.tsx
        │   ├── Input.tsx
        │   └── ErrorMessage.tsx
        └── api/
            └── apiClient.ts
```

# Testing Strategy
Tests cover component inputs and rendered output — not implementation details.
Keep tests next to their components in the same folder