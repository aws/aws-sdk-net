using System.Text.RegularExpressions;
using SmithyDotNet.Generator.Writers;
using Xunit;

namespace SmithyDotNet.Generator.Tests.Writers;

/// <summary>
/// Covers <see cref="DocumentationFormatter.ToMarkdown"/> for the closed set of tags that appear in
/// AWS service <c>@documentation</c> (p, br, a, code, b/strong, i/em, ul/ol/li, pre, and the
/// structural wrappers fullname/note/important/dl/dt/dd), plus <see cref="DocumentationFormatter.Cleanup"/>.
/// </summary>
public class DocumentationFormatterTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void EmptyInputReturnsEmpty(string? input)
    {
        Assert.Equal(string.Empty, DocumentationFormatter.ToMarkdown(input));
    }

    [Fact]
    public void ConvertsInlineCode()
    {
        Assert.Equal("Call `PutAuditEvents` now.", DocumentationFormatter.ToMarkdown("Call <code>PutAuditEvents</code> now."));
    }

    [Fact]
    public void ConvertsBoldAndItalic()
    {
        Assert.Equal("**bold** and *italic*", DocumentationFormatter.ToMarkdown("<b>bold</b> and <i>italic</i>"));
        Assert.Equal("**strong** and *em*", DocumentationFormatter.ToMarkdown("<strong>strong</strong> and <em>em</em>"));
    }

    [Fact]
    public void ConvertsAnchorToMarkdownLink()
    {
        Assert.Equal(
            "See [the guide](https://docs.aws.amazon.com/).",
            DocumentationFormatter.ToMarkdown("""See <a href="https://docs.aws.amazon.com/">the guide</a>."""));
    }

    [Fact]
    public void ConvertsParagraphsToBlankLineSeparated()
    {
        Assert.Equal("First.\n\nSecond.", DocumentationFormatter.ToMarkdown("<p>First.</p><p>Second.</p>"));
    }

    [Fact]
    public void ConvertsListItemsToBullets()
    {
        var result = DocumentationFormatter.ToMarkdown("<ul><li>One</li><li>Two</li></ul>");
        Assert.Contains("- One", result);
        Assert.Contains("- Two", result);
    }

    [Fact]
    public void ConvertsListItemsWithoutClosingTags()
    {
        var result = DocumentationFormatter.ToMarkdown("<ul><li>One<li>Two</ul>");
        Assert.Contains("- One", result);
        Assert.Contains("- Two", result);
    }

    [Fact]
    public void FlattensBlockTagsNestedInListItems()
    {
        // Item text is commonly wrapped in <p>; the marker must stay on the same line as its text.
        var result = DocumentationFormatter.ToMarkdown("<ul><li><p>one</p></li><li><p>two</p></li></ul>");
        Assert.Equal("- one\n- two", result);
    }

    [Fact]
    public void ConvertsBrTagsToParagraphBreaks()
    {
        // MediaLive's InputTimecodeSource docs separate sentences with <br>; deleting the tag
        // outright ran them together ("EMBEDDED.Choose").
        Assert.Equal(
            "Choose EMBEDDED.\n\nChoose ZEROBASED.\n\nThere is no default.",
            DocumentationFormatter.ToMarkdown("Choose EMBEDDED.<br>Choose ZEROBASED.<br>There is no default."));
        Assert.Equal("One.\n\nTwo.", DocumentationFormatter.ToMarkdown("One.<br/>Two."));
    }

    [Fact]
    public void FlattensBrInsideListItems()
    {
        // Inside a bullet the item stays on one line, so a <br> is a space, not a break.
        Assert.Equal("- One same item", DocumentationFormatter.ToMarkdown("<ul><li>One<br>same item</li></ul>"));
    }

    [Fact]
    public void ConvertsPreCodeToFencedBlock()
    {
        // SimpleDB wraps multi-line examples in <pre><code>; the line structure must survive as a
        // fenced block rather than collapsing into one inline span.
        Assert.Equal(
            "Intro.\n\n```\nExample line one.\nExample line two.\n```",
            DocumentationFormatter.ToMarkdown("<p>Intro.</p> <pre><code> Example line one.\nExample line two. </code></pre>"));
    }

    [Fact]
    public void UnwrapsStructuralTagsKeepingText()
    {
        Assert.Equal("Amazon Service", DocumentationFormatter.ToMarkdown("<fullname>Amazon Service</fullname>"));
        Assert.Equal("Heads up.", DocumentationFormatter.ToMarkdown("<note>Heads up.</note>"));
        Assert.Equal("Careful.", DocumentationFormatter.ToMarkdown("<important>Careful.</important>"));
    }

    [Fact]
    public void DecodesHtmlEntities()
    {
        Assert.Equal("a & b < c", DocumentationFormatter.ToMarkdown("a &amp; b &lt; c"));
    }

    [Fact]
    public void PreservesUnknownTagsAsLiteralText()
    {
        // An unrecognized tag is content, not markup — it must survive, not be stripped with its text.
        Assert.Equal("Use the <region> placeholder.", DocumentationFormatter.ToMarkdown("Use the <region> placeholder."));
    }

    [Fact]
    public void PreservesEncodedPlaceholdersInsideCode()
    {
        // Network Firewall docs embed a literal <region> placeholder as &lt;region&gt; inside <code>.
        // The reader should see the angle brackets; they are content, not markup.
        var result = DocumentationFormatter.ToMarkdown("<code>https://network-firewall.&lt;region&gt;.amazonaws.com</code>");
        Assert.Equal("`https://network-firewall.<region>.amazonaws.com`", result);
    }

    [Fact]
    public void RealisticServiceDocLeavesNoResidualTags()
    {
        // Mirrors the shape of an actual service description (CloudTrail Data), exercising p, code,
        // a, and nested inline tags together.
        const string doc =
            "<p>The CloudTrail Data Service lets you ingest events into CloudTrail from any source. " +
            "After you run <code>PutAuditEvents</code>, see the " +
            """<a href="https://docs.aws.amazon.com/">CloudTrail Lake</a> docs for <b>details</b>.</p>""";

        var result = DocumentationFormatter.ToMarkdown(doc);

        Assert.DoesNotMatch(new Regex("</?[a-zA-Z][^>]*>"), result);
        Assert.Contains("`PutAuditEvents`", result);
        Assert.Contains("[CloudTrail Lake](https://docs.aws.amazon.com/)", result);
        Assert.Contains("**details**", result);
    }

    [Fact]
    public void CleanupLeavesMatchedCustomTagUntouched()
    {
        Assert.Equal(
            "Contents of the <filename>server.properties</filename> file.",
            DocumentationFormatter.Cleanup("<p>Contents of the <filename>server.properties</filename> file.</p>"));
    }

    [Fact]
    public void CleanupEscapesUnmatchedTag()
    {
        // A lone <port> (no closing tag) is an unescaped placeholder, not real markup.
        Assert.Equal(
            "Specify the port as &lt;port&gt;.",
            DocumentationFormatter.Cleanup("<p>Specify the port as <port>.</p>"));
    }

    [Fact]
    public void CleanupEscapesUnmatchedTagNestedInRealMarkup()
    {
        Assert.Equal(
            "An S3 URL in the format s3://<i>&lt;bucket_name&gt;</i>.",
            DocumentationFormatter.Cleanup("<p>An S3 URL in the format s3://<i><bucket_name></i>.</p>"));
    }

    [Fact]
    public void CleanupEscapesXmlExampleWithPrefixedAttributesInCode()
    {
        // S3's PutBucketAcl docs: balanced, so only the prefixed attributes mark it as an example.
        Assert.Equal(
            "By URI: <c>&lt;Grantee xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:type=\"Group\"&gt;&lt;URI&gt;uri&lt;/URI&gt;&lt;/Grantee&gt;</c>",
            DocumentationFormatter.Cleanup("<p>By URI: <code><Grantee xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:type=\"Group\"><URI>uri</URI></Grantee></code></p>"));
    }

    [Fact]
    public void CleanupEscapesBareAmpersand()
    {
        // A bare '&' (not part of &amp;/&lt;/&gt;) is unescaped text, same defect as an unescaped tag.
        Assert.Equal(
            "Special characters -._~:/?#&amp;=,",
            DocumentationFormatter.Cleanup("<p>Special characters -._~:/?#&=,</p>"));
    }

    [Fact]
    public void CleanupLeavesAlreadyEscapedAmpersandUntouched()
    {
        // ApiGatewayV2's CreateStageRequest.StageVariables docs already escape this correctly.
        Assert.Equal(
            "Variable names must match [A-Za-z0-9-._~:/?#&amp;=,]+.",
            DocumentationFormatter.Cleanup("<p>Variable names must match [A-Za-z0-9-._~:/?#&amp;=,]+.</p>"));
    }

    [Fact]
    public void CleanupEscapesBareLessThan()
    {
        // SimpleEmailV2's MessageInsightsFilters.LastEngagementEvent docs use '<' as "comes before".
        Assert.Equal(
            "The ordering is as follows: <c>OPEN</c> &lt; <c>CLICK</c>.",
            DocumentationFormatter.Cleanup("<p>The ordering is as follows: <code>OPEN</code> < <code>CLICK</code>.</p>"));
    }

    [Fact]
    public void CleanupLeavesNumericCharacterReferenceUntouched()
    {
        // RDS's FailoverState.Status docs use &#150; (an en dash).
        Assert.Equal(
            "pending &#150; The service received a request to switch over.",
            DocumentationFormatter.Cleanup("<p>pending &#150; The service received a request to switch over.</p>"));
    }

    [Theory]
    // Standalone, the common case (IoT FleetWise, Neptune Data, Proton).
    [InlineData("<p>Default: <code/></p>", "Default: <code/>")]
    // Next to a real pair of the same name (SageMaker): must not tip the count and escape <i>record</i>.
    [InlineData("<p>A <i>record</i> <i/> is a single unit of input data.</p>", "A <i>record</i> <i/> is a single unit of input data.")]
    // Inside <code> (DocDB Elastic).
    [InlineData("<p>Valid actions are <code>ENGINE_UPDATE<i/> </code>.</p>", "Valid actions are <c>ENGINE_UPDATE<i/> </c>.")]
    // With attributes it is an XML example, not markup (MediaConvert): escaped like any unmatched tag.
    [InlineData("<p>Adds <Accessibility value=\"caption\"/> to the manifest.</p>", "Adds &lt;Accessibility value=\"caption\"/&gt; to the manifest.")]
    public void CleanupHandlesSelfClosingTags(string input, string expected)
    {
        // A bare self-closing tag is complete on its own and survives; one with attributes is an unescaped
        // XML example and gets escaped.
        Assert.Equal(expected, DocumentationFormatter.Cleanup(input));
    }
}
