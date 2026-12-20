# FazApps.Versioning

A small `SemanticVersion` value type: major/minor/patch plus optional metadata, with parsing and comparison operators.

## Usage

```csharp
using FazApps.Versioning;

if (!SemanticVersion.TryParse(rawVersion, out var version))
{
    version = new SemanticVersion(0, 0, 0, "dev");
}

if (latestVersion > version)
{
    // an update is available
}
```
