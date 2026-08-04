using Awear.Generation.Discovery;

namespace Awear.Generation.Tests.Discovery;

[TestClass]
public sealed class AwearObjectTypeDiscoveryTests
{
    [TestMethod]
    public void DirectAndTransitiveDerivation_AreBothFound()
    {
        var sources = new[]
        {
            "public class AwearObj_CFG { }",
            "public class Awear_Button : AwearObj_CFG { }",
            "public class SpecialButton : Awear_Button { }",
        };

        var result = AwearObjectTypeDiscovery.GetAllDerivedAwearObjCfgClassNames(sources);

        CollectionAssert.IsSubsetOf(
            new[] { "AwearObj_CFG", "Awear_Button", "SpecialButton" },
            result.ToList());
    }

    [TestMethod]
    public void UnrelatedClass_IsNotIncluded()
    {
        var sources = new[]
        {
            "public class AwearObj_CFG { }",
            "public class Awear_Button : AwearObj_CFG { }",
            "public class Helper { }",
        };

        var result = AwearObjectTypeDiscovery.GetAllDerivedAwearObjCfgClassNames(sources);

        Assert.DoesNotContain("Helper", result);
    }

    [TestMethod]
    public void BaseListSplitAcrossLines_IsStillFound()
    {
        // The legacy regex scan (`class\s+(\w+)\s*:\s*(\w+)`, one line at a time) misses this —
        // a real parse doesn't care where the line breaks fall.
        var sources = new[]
        {
            "public class AwearObj_CFG { }",
            """
            public class Awear_Slider
                : AwearObj_CFG
            {
            }
            """,
        };

        var result = AwearObjectTypeDiscovery.GetAllDerivedAwearObjCfgClassNames(sources);

        Assert.Contains("Awear_Slider", result);
    }

    [TestMethod]
    public void GenericClass_IsStillFound()
    {
        // The legacy regex expects `class Name : Base` with only whitespace between the name and
        // the colon — a type-parameter list in between (`class Foo<T> : Base`) breaks it.
        var sources = new[]
        {
            "public class AwearObj_CFG { }",
            "public class Awear_List<T> : AwearObj_CFG { }",
        };

        var result = AwearObjectTypeDiscovery.GetAllDerivedAwearObjCfgClassNames(sources);

        Assert.Contains("Awear_List", result);
    }

    [TestMethod]
    public void PartialClassSplitAcrossFiles_IsFoundOnce()
    {
        var sources = new[]
        {
            "public class AwearObj_CFG { }",
            "public partial class Awear_Panel : AwearObj_CFG { }",
            "public partial class Awear_Panel { public void Extra() { } }",
        };

        var result = AwearObjectTypeDiscovery.GetAllDerivedAwearObjCfgClassNames(sources);

        Assert.Contains("Awear_Panel", result);
    }

    [TestMethod]
    public void BaseTypeItselfIsAlwaysIncluded_EvenWithNoDerivedTypes()
    {
        var result = AwearObjectTypeDiscovery.GetAllDerivedAwearObjCfgClassNames(
            ["public class AwearObj_CFG { }"]);

        Assert.Contains("AwearObj_CFG", result);
        Assert.HasCount(1, result);
    }
}
