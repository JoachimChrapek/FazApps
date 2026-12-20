# CLAUDE.md

Guidance for Claude Code when working in this repository.

## Git rule (important)

The owner decides on git operations. Ask before committing or pushing unless they say otherwise. **Never push a release tag or publish a package to nuget.org without the owner's explicit OK** — a version published to nuget.org can't be deleted, only unlisted. Read-only commands (`git status`, `git diff`, `git log`) are fine.

## What this repo is

Shared .NET libraries, each an independent NuGet package with no project references between them. Consumed by LifeManagement and other FazApps projects as package references, not project references. See `README.md` for the package list.

## Build & test

```bash
dotnet build FazApps.sln
dotnet test --solution FazApps.sln
```

## Conventions

- `net10.0`, C# 14, nullable enabled, via `Directory.Build.props`.
- Central package management: versions go in `Directory.Packages.props`; `<PackageReference>` entries have no version.
- A project named `*.Tests` is an xUnit v3 test project (via `Directory.Build.props`); it only needs a `<ProjectReference>` to the library it tests.
- Every packable project gets its `README.md` packed automatically (`Directory.Build.props`); keep it short with one usage example.
- Default `<Version>0.0.0-dev</Version>`; the real version is only ever passed by `release.yml` via `-p:Version=...`. Don't hand-edit `<Version>` in a `.csproj`.

## Versioning rule

SemVer. **Once a package is at 1.0.0, a breaking change to its public API is a new major version**, no exceptions. `FazApps.Result`'s predecessor (`FazApp.Result`, singular, up to 0.1.7) stays published on nuget.org under its old id but isn't maintained from this repo; `FazApps.Result` is a distinct package id and starts fresh at 1.0.0 like the rest.

## Releasing

Tag `<PackageId>/<version>` (e.g. `FazApps.Logging/1.0.0`) triggers `release.yml`: tests run, the package is packed with that version, and pushed to nuget.org via Trusted Publishing. Only the owner pushes release tags.
