# 0003. Use React for the web frontend

## Status

Accepted

## Context

MyNotes needs a browser UI for working with notes. The backend already exposes a separate API.

## Decision

Use React for the browser frontend and consume the backend API from it.

## Consequences

- The web UI can compose components around note workflows and evolve separately from the API implementation.
- The frontend needs JavaScript build tooling, and changes to the API contract may require corresponding updates to the UI.
