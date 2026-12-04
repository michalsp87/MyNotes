# 0002. Use Kotlin for the native Android app

## Status

Accepted

## Context

The existing mobile app targets Android and already uses Kotlin. Keeping its current language lets the project build on the existing Android code and tooling.

## Decision

Use Kotlin for the native Android app in `mobile/`.

## Consequences

- Android features and tests continue to build on the existing Kotlin and Gradle setup.
- Adding iOS or sharing code across platforms requires a separate decision.
