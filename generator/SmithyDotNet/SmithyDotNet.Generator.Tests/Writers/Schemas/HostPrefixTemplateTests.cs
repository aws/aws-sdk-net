using SmithyDotNet.Generator.Generation.Schemas;
using Xunit;

namespace SmithyDotNet.Generator.Tests.Writers.Schemas;

public class HostPrefixTemplateTests
{
    [Theory]
    [InlineData("{a}.", "|.", "1")]
    [InlineData("data-{b}-{a}.", "data-|-|.", "0,1")]
    [InlineData("static.", "static.", "")]
    public void TemplateIsSplitIntoLiteralsAndLabelMemberIndexes(string template, string literals, string labels)
    {
        var split = HostPrefixTemplate.Split("Op", template, ["b", "a"]);

        Assert.Equal(literals, string.Join("|", split.Literals));
        Assert.Equal(labels, string.Join(",", split.Labels));
    }

    [Fact]
    public void LabelThatIsNotAnInputMemberFailsGeneration()
    {
        var ex = Assert.Throws<GeneratorException>(() => HostPrefixTemplate.Split("Op", "{missing}.", ["a"]));

        Assert.Equal("Operation 'Op' names host prefix label 'missing', which is not a member of its input.", ex.Message);
    }
}
