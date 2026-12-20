# FazApps

Shared .NET libraries, published as NuGet packages and consumed by [LifeManagement](https://github.com/JoachimChrapek/LifeManagement) and other FazApps projects.

| Package | Description |
|---|---|
| [FazApps.Json](src/FazApps.Json) | Deep merge/diff for `JsonNode` trees, plus a camelCase JSON serialization utility. |
| [FazApps.Logging](src/FazApps.Logging) | Serilog bootstrap/host wiring and `ILogger` extensions. |
| [FazApps.Utilities](src/FazApps.Utilities) | Small general-purpose helpers (currently a URL combiner). |
| [FazApps.Versioning](src/FazApps.Versioning) | A `SemanticVersion` value type. |
| [FazApps.Result](src/FazApps.Result) | A Result-pattern implementation. |

Each package's own README has a usage example.

## Build & test

```bash
dotnet build FazApps.sln
dotnet test --solution FazApps.sln
```

Requires the .NET 10 SDK. Tests run on the Microsoft.Testing.Platform runner (via `global.json`), which `xunit.v3` needs on the .NET 10 SDK.

## Versioning

[SemVer](https://semver.org/). Once a package reaches 1.0.0, **any breaking change to its public API is a new major version**. See each package's README for its current status.

A local build always carries `<Version>0.0.0-dev</Version>` from `Directory.Build.props` — the real version is only ever set by the release pipeline, so a local build can never be mistaken for a release.

## Releasing

Releases are driven by git tags of the form `<PackageId>/<version>`, e.g. `FazApps.Json/1.0.0` or `FazApps.Result/1.0.0`. Pushing such a tag:

1. runs the whole solution's tests,
2. packs `src/<PackageId>/<PackageId>.csproj` with `-p:Version=<version>`,
3. pushes the `.nupkg` and `.snupkg` to nuget.org (skipping if that version already exists).

See `.github/workflows/release.yml`.

**Push one release tag at a time** (`git push origin <tag>`). GitHub Actions reliably triggers the workflow for a single tag push; pushing several tags in one `git push` command was observed to trigger no runs at all for any of them. If that happens, use `workflow_dispatch` (`gh workflow run release.yml -f package=<Id> -f version=<version>`) to run the release for a tag that already exists but didn't trigger — it skips only the optional "create GitHub release" step, which only runs for an actual tag push.

## Trying a library change before release

1. `dotnet pack src/<PackageId> -o ~/local-nuget -p:Version=<next>-dev.1`
2. In the consuming repo, add a `nuget.config` (not committed) that adds `~/local-nuget` as a package source.
3. Point the consumer's `Directory.Packages.props` at the `-dev` version.

## Repository layout

```
FazApps.sln
Directory.Build.props        shared TFM/nullable/langversion + package metadata
Directory.Packages.props     central package versions
global.json
src/<PackageId>/<PackageId>.csproj + code + README.md (the package's nuget readme)
tests/<PackageId>.Tests/
.github/workflows/ci.yml       build + test + pack, on PRs and pushes to main
.github/workflows/release.yml  tag-triggered: test, pack, push to nuget.org
```
