using System.Text.Json.Nodes;

namespace FazApps.Json.Tests;

public class JsonMergerTests
{
    [Fact]
    public void Merge_OverrideValue_ReplacesBaseValue()
    {
        var result = JsonMerger.Merge(Parse("""{"A":1,"B":2}"""), Parse("""{"B":3}"""));

        AssertJson("""{"A":1,"B":3}""", result);
    }

    [Fact]
    public void Merge_NestedObjects_AreMergedRecursively()
    {
        var result = JsonMerger.Merge(Parse("""{"A":{"X":1,"Y":{"P":1,"Q":2}}}"""), Parse("""{"A":{"Y":{"Q":5},"Z":3}}"""));

        AssertJson("""{"A":{"X":1,"Y":{"P":1,"Q":5},"Z":3}}""", result);
    }

    [Fact]
    public void Merge_Arrays_AreReplacedNotMerged()
    {
        var result = JsonMerger.Merge(Parse("""{"A":[1,2,3]}"""), Parse("""{"A":[4]}"""));

        AssertJson("""{"A":[4]}""", result);
    }

    [Fact]
    public void Merge_KeysMissingInOverride_AreKeptFromBase()
    {
        var result = JsonMerger.Merge(Parse("""{"A":1,"New":{"K":true}}"""), Parse("""{"A":2}"""));

        AssertJson("""{"A":2,"New":{"K":true}}""", result);
    }

    [Fact]
    public void Merge_NullInOverride_RemovesKey()
    {
        var result = JsonMerger.Merge(Parse("""{"A":1,"Dict":{"a":"u1","b":"u2"}}"""), Parse("""{"A":null,"Dict":{"a":null}}"""));

        AssertJson("""{"Dict":{"b":"u2"}}""", result);
    }

    [Fact]
    public void Merge_NullInOverrideObjectWithoutBaseKey_IsNotAdded()
    {
        var result = JsonMerger.Merge(new JsonObject(), Parse("""{"Z":{"Q":null,"R":1}}"""));

        AssertJson("""{"Z":{"R":1}}""", result);
    }

    [Fact]
    public void Merge_ObjectOverridingValue_ReplacesValue()
    {
        var result = JsonMerger.Merge(Parse("""{"A":1}"""), Parse("""{"A":{"X":1}}"""));

        AssertJson("""{"A":{"X":1}}""", result);
    }

    [Fact]
    public void Merge_NullNode_ReturnsCopyOfOtherNode()
    {
        var node = Parse("""{"A":1}""");

        var mergedWithNullOverride = JsonMerger.Merge(node, null);
        var mergedWithNullBase = JsonMerger.Merge(null, node);

        AssertJson("""{"A":1}""", mergedWithNullOverride);
        AssertJson("""{"A":1}""", mergedWithNullBase);
        Assert.NotSame(node, mergedWithNullOverride);
        Assert.NotSame(node, mergedWithNullBase);
    }

    [Fact]
    public void Merge_NullBase_RemovesNullKeysLikeEmptyBase()
    {
        var overrideNode = Parse("""{"A":null,"B":{"C":null,"D":1}}""");

        AssertJson("""{"B":{"D":1}}""", JsonMerger.Merge(null, overrideNode));
        AssertJson("""{"B":{"D":1}}""", JsonMerger.Merge(new JsonObject(), overrideNode));
    }

    [Fact]
    public void Merge_NullBaseAndValueOverride_ReturnsCopyOfValue()
    {
        AssertJson("[1,2]", JsonMerger.Merge(null, JsonNode.Parse("[1,2]")));
    }

    [Fact]
    public void Merge_BothNull_ReturnsNull()
    {
        Assert.Null(JsonMerger.Merge(null, null));
    }

    [Fact]
    public void Merge_Result_CanBeAttachedToAnotherParent()
    {
        var node = Parse("""{"A":1}""");
        _ = new JsonObject { ["Parent"] = node };

        var parent = new JsonObject { ["Merged"] = JsonMerger.Merge(node, null) };

        AssertJson("""{"Merged":{"A":1}}""", parent);
    }

    [Fact]
    public void Merge_DoesNotModifyInputs()
    {
        var baseNode = Parse("""{"A":{"X":1},"B":[1]}""");
        var overrideNode = Parse("""{"A":{"X":2,"Y":null},"B":[2]}""");

        JsonMerger.Merge(baseNode, overrideNode);

        AssertJson("""{"A":{"X":1},"B":[1]}""", baseNode);
        AssertJson("""{"A":{"X":2,"Y":null},"B":[2]}""", overrideNode);
    }

    [Fact]
    public void Diff_KeepsOnlyValuesDifferentFromBase()
    {
        var result = JsonMerger.Diff(Parse("""{"A":{"X":1,"Y":2},"B":[1,2],"C":"c"}"""), Parse("""{"A":{"X":1,"Y":5},"B":[1,2],"C":"c"}"""));

        AssertJson("""{"A":{"Y":5}}""", result);
    }

    [Fact]
    public void Diff_KeepsKeysMissingInBase()
    {
        var result = JsonMerger.Diff(Parse("""{"A":1}"""), Parse("""{"A":1,"Old":{"K":7}}"""));

        AssertJson("""{"Old":{"K":7}}""", result);
    }

    [Fact]
    public void Diff_KeepsNullsThatRemoveBaseKeys()
    {
        var result = JsonMerger.Diff(Parse("""{"Dict":{"a":"u1","b":"u2"}}"""), Parse("""{"Dict":{"a":null,"b":"u2"}}"""));

        AssertJson("""{"Dict":{"a":null}}""", result);
    }

    [Fact]
    public void Diff_ArrayDifferentFromBase_IsKeptWhole()
    {
        var result = JsonMerger.Diff(Parse("""{"A":[1,2]}"""), Parse("""{"A":[1,3]}"""));

        AssertJson("""{"A":[1,3]}""", result);
    }

    [Fact]
    public void Diff_IdenticalObjects_ReturnsEmptyObject()
    {
        var node = Parse("""{"A":{"X":1},"B":[1],"C":null}""");

        AssertJson("{}", JsonMerger.Diff(node, node.DeepClone().AsObject()));
    }

    [Fact]
    public void Diff_MergedOntoBase_GivesSameResultAsOriginalOverride()
    {
        var baseNode = Parse("""{"A":{"X":1,"Y":2,"Dict":{"a":"u1","b":"u2"}},"Arr":[1,2],"New":{"K":true}}""");
        var overrideNode = Parse("""{"A":{"X":1,"Y":5,"Dict":{"a":null,"c":"u3"}},"Arr":[1,2],"Old":7}""");

        var diff = JsonMerger.Diff(baseNode, overrideNode);

        Assert.True(JsonNode.DeepEquals(JsonMerger.Merge(baseNode, overrideNode), JsonMerger.Merge(baseNode, diff)));
    }

    private static JsonObject Parse(string json) => JsonNode.Parse(json)!.AsObject();

    private static void AssertJson(string expected, JsonNode? actual)
    {
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(expected), actual), $"Expected {expected}, got {actual?.ToJsonString()}");
    }
}
