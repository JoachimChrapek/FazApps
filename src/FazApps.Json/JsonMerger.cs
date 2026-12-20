using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Nodes;

namespace FazApps.Json;

public static class JsonMerger
{
    // Objects are merged recursively, arrays and values are replaced, explicit null in override removes the key
    // Always returns a new node, inputs are never returned or modified
    [return: NotNullIfNotNull(nameof(baseNode))]
    [return: NotNullIfNotNull(nameof(overrideNode))]
    public static JsonNode? Merge(JsonNode? baseNode, JsonNode? overrideNode)
    {
        if (overrideNode is null)
        {
            return baseNode?.DeepClone();
        }

        if (baseNode is null && overrideNode is JsonObject)
        {
            baseNode = new JsonObject();
        }

        if (baseNode is JsonObject baseObj && overrideNode is JsonObject overrideObj)
        {
            var result = new JsonObject();

            foreach (var kvp in baseObj)
            {
                result[kvp.Key] = kvp.Value?.DeepClone();
            }

            foreach (var kvp in overrideObj)
            {
                if (kvp.Value is null)
                {
                    result.Remove(kvp.Key);
                }
                else if (kvp.Value is JsonObject)
                {
                    result[kvp.Key] = Merge(result[kvp.Key] as JsonObject ?? new JsonObject(), kvp.Value);
                }
                else
                {
                    result[kvp.Key] = kvp.Value.DeepClone();
                }
            }

            return result;
        }

        return overrideNode.DeepClone();
    }

    // Returns minimal override that gives the same Merge result as overrideObj, keeping only values that differ from baseObj
    public static JsonObject Diff(JsonObject baseObj, JsonObject overrideObj)
    {
        var result = new JsonObject();

        foreach (var kvp in overrideObj)
        {
            if (!baseObj.TryGetPropertyValue(kvp.Key, out var baseValue))
            {
                result[kvp.Key] = kvp.Value?.DeepClone();
            }
            else if (baseValue is JsonObject baseChild && kvp.Value is JsonObject overrideChild)
            {
                var childDiff = Diff(baseChild, overrideChild);

                if (childDiff.Count > 0)
                {
                    result[kvp.Key] = childDiff;
                }
            }
            else if (!JsonNode.DeepEquals(baseValue, kvp.Value))
            {
                result[kvp.Key] = kvp.Value?.DeepClone();
            }
        }

        return result;
    }
}
