# FazApps.Utilities

Small general-purpose helpers that don't yet warrant their own package.

- `FazApps.Utilities.Url.UrlHelper.Combine(params string[])` — joins URL path segments with a single `/`, trimming any existing leading/trailing slashes and skipping empty segments.

## Usage

```csharp
using FazApps.Utilities.Url;

var url = UrlHelper.Combine(baseUrl, "api/agents", agentId);
```
