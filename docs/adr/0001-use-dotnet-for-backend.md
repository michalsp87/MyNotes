# 0001. Use .NET 11 for the backend

## Status

Accepted

## Context

The ASP.NET Core API and its tests already target `net11.0`. The team needs a predictable SDK for local development and CI, and a plan for staying on a supported release.

## Decision

Keep .NET 11 for the backend. `global.json` selects the `11.0.1xx` SDK feature band and allows newer patches within it. Backend CI installs the SDK from the same file.

## Consequences

- Apply SDK patches within the selected band and update the baseline in `global.json` as needed.
- Plan to move to a supported release before .NET 11 reaches end of support. At the next major upgrade, prefer LTS unless a specific requirement justifies a short-term release and its shorter upgrade window.
- Check Entity Framework Core compatibility and support separately when upgrading the runtime or provider.
