# FazApps.Json

Deep merge/diff helpers for `System.Text.Json` `JsonNode` trees, and a small camelCase JSON serialization utility.

- `JsonMerger.Merge(base, override)` — recursively merges two `JsonNode` trees: objects merge key by key, arrays and scalar values are replaced wholesale, and an explicit `null` in the override removes the key. Never mutates its inputs.
- `JsonMerger.Diff(base, override)` — the inverse: given a base and a merged result, returns the minimal override that reproduces it.
- `IJsonUtility` / `JsonUtility` — `Serialize`/`Deserialize` using camelCase property naming and string enum conversion.
- `AddJson()` — registers `IJsonUtility` with DI.

## Usage

```csharp
using FazApps.Json;

// DI registration
builder.Services.AddJson();

// Merging two configuration layers
var merged = JsonMerger.Merge(baseConfig, overrideConfig);
```
