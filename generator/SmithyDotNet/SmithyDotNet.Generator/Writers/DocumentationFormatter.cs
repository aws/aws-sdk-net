using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using SmithyDotNet.Generator.Generation;
using SmithyDotNet.Generator.Generation.Operations;
using SmithyDotNet.Generator.Model.Shapes;
using SmithyDotNet.Generator.Model.Traits;
using SmithyDotNet.Generator.Writers.Shapes;

namespace SmithyDotNet.Generator.Writers;

/// <summary>
/// Transforms a Smithy <c>@documentation</c> HTML string into the XML-doc body text the
/// AWS SDK for .NET emits. 
/// <para />
/// Port of the existing C2J generator's <c>CleanupDocumentation</c> / <c>RemoveSnippets</c> / 
/// <c>WriteCommentBlock</c> (<c>ServiceClientGeneratorLib/Generators/BaseGenerator.cs</c>) so
/// doc-comment content matches the current SDK.
/// </summary>
public static partial class DocumentationFormatter
{
    /// <summary>
    /// Removes unnecessary tags from the documentation and formats paragraph tags correctly.
    /// Returns the cleaned body with embedded <c>\n</c> line separators (NOT prefixed with
    /// <c>/// </c>), or <see cref="string.Empty"/> for null/empty input.
    /// </summary>
    public static string Cleanup(string? documentation)
    {
        if (string.IsNullOrEmpty(documentation))
        {
            return string.Empty;
        }

        // Collapse authoring whitespace (newlines + indentation in the source doc) to single
        // spaces. The meaningful line breaks (<para> blocks) are inserted further down, after
        // this runs.
        documentation = WhitespaceRegex().Replace(documentation, " ");

        // The "<code>" tag means something different in XML docs (multiple lines); replace with "<c>".
        documentation = documentation
            .Replace("<code>", "<c>")
            .Replace("</code>", "</c>");

        // An XML example in a <code> span (S3's <Grantee xmlns:xsi="..." xsi:type="...">) is text, as C2J's docs.json
        // had it: SDKDocGenerator fails on a prefixed attribute name.
        documentation = CodeSpanRegex().Replace(documentation, span => PrefixedAttributeRegex().IsMatch(span.Value)
            ? $"<c>{span.Groups["body"].Value.Replace("<", "&lt;").Replace(">", "&gt;")}</c>"
            : span.Value);

        documentation = documentation
            .Replace("<br>", "")
            .Replace("<p>", "\n<para>\n")
            .Replace("</p>", "\n</para>\n")
            .Replace("<fullname>", "")
            .Replace("</fullname>", "")
            .Replace("<function>", "")
            .Replace("</function>", "")
            .Replace("<p/>", "")
            .Trim();

        documentation = PTagRegex().Replace(documentation, "\n<para>\n");
        documentation = TagsRegex().Replace(documentation, "");

        // Remove examples because these will be wire protocol examples.
        documentation = RemoveSnippets(documentation, "<examples>", "</examples>");

        // Remove commented out documentation.
        documentation = RemoveSnippets(documentation, "<!--", "-->");
        documentation = RemoveSnippets(documentation, "<!--", "-->");

        // Remove the first para tags since it is just the first paragraph in the summary.
        // This also cleans up documentation that only contains one para block.
        if (documentation.StartsWith("<para>", StringComparison.Ordinal))
        {
            var closePos = documentation.IndexOf("</para>", StringComparison.Ordinal);
            if (closePos < 0)
            {
                throw new GeneratorException($"Documentation is missing closing tag (ie </p> or </para>): {documentation}");
            }

            var firstParaContent = documentation["<para>".Length..closePos];
            documentation = firstParaContent + documentation[(closePos + "</para>".Length)..];
        }

        // Adjacent paragraphs with no whitespace between them ("</p><p>") leave a triple newline
        // after the first-para strip, which would render as two blank comment lines.
        documentation = NewlineRunRegex().Replace(documentation, "\n\n");

        // A bare '&', or a '<' that doesn't start a tag (e.g. "OPEN < CLICK"), is unescaped text and
        // breaks the doc comment's XML.
        documentation = EscapeMismatchedTags(documentation);
        documentation = BareAmpersandRegex().Replace(documentation, "&amp;");
        documentation = BareLessThanRegex().Replace(documentation, "&lt;");

        // Insert line breaks around 80 character line length.
        var sb = new StringBuilder();
        var currentLineLength = 0;
        foreach (var c in documentation)
        {
            if (c == '\n')
            {
                currentLineLength = 0;
                sb.Append(c);
            }
            else if (c == ' ' && currentLineLength > 80)
            {
                currentLineLength = 0;
                sb.Append('\n');
            }
            else
            {
                currentLineLength++;
                sb.Append(c);
            }
        }

        return sb.ToString().Trim();
    }

    /// <summary>
    /// Converts a Smithy <c>@documentation</c> HTML string into Markdown for the NuGet package README.
    /// Handles the tags present across the service models (<c>p</c>, <c>br</c>, <c>a</c>, <c>code</c>,
    /// <c>b</c>/<c>strong</c>, <c>i</c>/<c>em</c>, <c>ul</c>/<c>ol</c>/<c>li</c>, <c>pre</c>); any
    /// other tag is kept as literal text. Returns <see cref="string.Empty"/> for null/empty input.
    /// </summary>
    public static string ToMarkdown(string? documentation)
    {
        if (string.IsNullOrEmpty(documentation))
        {
            return string.Empty;
        }

        // Stash <pre> blocks before the whitespace collapse below flattens their line structure;
        // they re-enter as fenced code blocks at the very end, past every pass that could rewrite
        // their content. The placeholders use private-use-area characters no service doc contains.
        var preBlocks = new List<string>();
        var text = PreBlockRegex().Replace(documentation, match =>
        {
            preBlocks.Add(WebUtility.HtmlDecode(match.Groups[1].Value).Trim());
            return $"\uE000{preBlocks.Count - 1}\uE001";
        });

        text = WhitespaceRegex().Replace(text, " ");

        text = InlineTagRegex("code").Replace(text, m => $"`{m.Groups[1].Value.Trim()}`");
        text = InlineTagRegex("b").Replace(text, m => $"**{m.Groups[1].Value.Trim()}**");
        text = InlineTagRegex("strong").Replace(text, m => $"**{m.Groups[1].Value.Trim()}**");
        text = InlineTagRegex("i").Replace(text, m => $"*{m.Groups[1].Value.Trim()}*");
        text = InlineTagRegex("em").Replace(text, m => $"*{m.Groups[1].Value.Trim()}*");
        text = AnchorRegex().Replace(text, m => $"[{m.Groups[2].Value.Trim()}]({m.Groups[1].Value})");

        // Collapse an item's inner tags to one line before it becomes a bullet: if the later
        // paragraph pass saw a nested <p>, it would split the "- " marker from its text. An item that
        // reduces to nothing (e.g. <li><p/></li>) is dropped rather than left as a bare "- ".
        text = ListItemRegex().Replace(text, m =>
        {
            var item = ParagraphRegex().Replace(m.Groups[1].Value, " ");
            item = BrTagRegex().Replace(item, " ");
            item = ResidualTagRegex().Replace(item, "");
            item = WhitespaceRegex().Replace(item, " ").Trim();
            return item.Length == 0 ? "" : $"\n- {item}";
        });

        // A <br> outside a list item becomes a paragraph break: deleting it outright runs the
        // surrounding sentences together (e.g. MediaLive's InputTimecodeSource docs).
        text = BrTagRegex().Replace(text, "\n\n");
        text = ParagraphRegex().Replace(text, "\n\n");
        text = ResidualTagRegex().Replace(text, "");

        // Decode after stripping tags, so decoded '<'/'>' in the text aren't re-read as markup.
        text = WebUtility.HtmlDecode(text);

        // Set each stashed <pre> placeholder off in its own paragraph so its fence starts at a line
        // boundary, then substitute the fenced blocks in after the newline normalization (their
        // inner line runs must survive verbatim).
        text = PrePlaceholderRegex().Replace(text, "\n\n$1\n\n");
        text = NewlineRunRegex().Replace(text, "\n\n");
        for (var i = 0; i < preBlocks.Count; i++)
        {
            text = text.Replace($"\uE000{i}\uE001", $"```\n{preBlocks[i]}\n```");
        }

        return text.Trim();
    }

    /// <summary>
    /// Writes each line of a cleaned documentation block as a <c>/// {line}</c> comment.
    /// Indentation is supplied by the writer's current block depth.
    /// </summary>
    public static void WriteCommentBlock(CodeWriter writer, string cleanedBlock)
    {
        foreach (var line in cleanedBlock.Split('\n'))
        {
            writer.WriteLine($"/// {line}");
        }
    }

    /// <summary>
    /// Writes a type-level XML doc summary. The <c>&lt;summary&gt;</c>/<c>&lt;/summary&gt;</c> tags are
    /// always emitted — even when <paramref name="cleanedDocumentation"/> is empty — so a public type
    /// whose shape carries no <c>@documentation</c> still satisfies CS1591, which is an error under
    /// <c>GenerateDocumentationFile</c>. The body is written only when present.
    /// </summary>
    public static void WriteClassSummary(CodeWriter writer, string cleanedDocumentation)
    {
        writer.WriteLine("/// <summary>");
        if (cleanedDocumentation.Length > 0)
        {
            WriteCommentBlock(writer, cleanedDocumentation);
        }

        writer.WriteLine("/// </summary>");
    }

    /// <summary>
    /// Writes the XML doc comment for an operation method — summary, the <c>&lt;param&gt;</c> tags, the
    /// async <c>cancellationToken</c>, the <c>&lt;returns&gt;</c> tag, an <c>&lt;exception&gt;</c> tag per
    /// modeled error, and the REST-API-reference <c>&lt;seealso&gt;</c>. Shared by the client and
    /// interface writers so the two cannot drift. <paramref name="parameters"/> defaults to the single
    /// <c>request</c> parameter of the request-taking overload; a <c>simpleMethods</c> overload passes its
    /// member parameters, and a <c>noArgOverloads</c> overload passes an empty list.
    /// </summary>
    public static void WriteOperationDocumentation(CodeWriter writer, GenerationContext context, Operation operation, bool isAsync, IReadOnlyList<(string Name, string Doc)>? parameters = null)
    {
        var cleaned = Cleanup(operation.Shape.GetDocumentation());
        writer.WriteLine("/// <summary>");
        if (cleaned.Length > 0)
        {
            WriteCommentBlock(writer, cleaned);
        }

        writer.WriteLine("/// </summary>");

        var paramTags = parameters ?? [("request", $"Container for the necessary parameters to execute the {operation.Name} service method.")];
        foreach (var (name, doc) in paramTags)
        {
            writer.WriteLine($"""/// <param name="{name}">{doc}</param>""");
        }

        if (isAsync)
        {
            writer.WriteLine("""/// <param name="cancellationToken">""");
            writer.WriteLine("///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.");
            writer.WriteLine("/// </param>");
        }

        writer.WriteLine($"/// <returns>The response from the {operation.Name} service method, as returned by {context.BaseName}.</returns>");

        foreach (var error in operation.Errors)
        {
            WriteExceptionTag(writer, context, error);
        }

        writer.WriteLine($"""/// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/{context.ServiceUid}/{operation.Shape.Id.Name}">REST API Reference for {operation.Name} Operation</seealso>""");
    }

    /// <summary>
    /// Writes a constructor's XML doc: the <c>&lt;summary&gt;</c> (one line per entry in
    /// <paramref name="summaryLines"/>, a blank entry emitting a blank <c>///</c> line) and one
    /// <c>&lt;param&gt;</c> per entry in <paramref name="paramTags"/>. Shared by the client's
    /// credential constructors and the <c>simpleConstructors</c> request/structure constructors.
    /// </summary>
    public static void WriteConstructorDocumentation(CodeWriter writer, IReadOnlyList<string> summaryLines, params (string Name, string Doc)[] paramTags)
    {
        writer.WriteLine("/// <summary>");
        foreach (var line in summaryLines)
        {
            writer.WriteLine(line.Length == 0 ? "/// " : $"/// {line}");
        }

        writer.WriteLine("/// </summary>");
        foreach (var (name, doc) in paramTags)
        {
            writer.WriteLine($"""/// <param name="{name}">{doc}</param>""");
        }
    }

    /// <summary>
    /// The <c>&lt;param&gt;</c> body for a <c>simpleMethods</c> parameter: the member's raw
    /// documentation lightly sanitized, or C2J's fallback sentence when the member has none. Ports
    /// C2J's <c>Member.GetParamDocumentationForOperation</c> — a lighter transform than
    /// <see cref="Cleanup"/> (it only strips <c>&lt;p&gt;</c>/newlines and maps <c>&lt;code&gt;</c>).
    /// </summary>
    public static string ParamDocForOperation(string documentation, string operationName) =>
        documentation.Length == 0
            ? $"A property of {operationName}Request used to execute the {operationName} service method."
            : SanitizeParamDoc(documentation);

    /// <summary>
    /// The <c>&lt;param&gt;</c> body for a <c>simpleConstructors</c> parameter: the member's raw
    /// documentation lightly sanitized, or C2J's fallback sentence when the member has none. Ports
    /// C2J's <c>Member.GetParamDocumentationForConstructor</c>.
    /// </summary>
    public static string ParamDocForConstructor(string documentation, string className, string propertyName) =>
        documentation.Length == 0
            ? $"Sets the {className} {propertyName} property"
            : SanitizeParamDoc(documentation);

    private static string SanitizeParamDoc(string documentation) => documentation
        .Replace("<p>", string.Empty)
        .Replace("</p>", string.Empty)
        .Replace("\n", string.Empty)
        .Replace("    ", " ")
        .Replace("<code>", "<c>")
        .Replace("</code>", "</c>");

    /// <summary>
    /// Writes an <c>&lt;exception cref="..."&gt;</c> doc tag for a single modeled operation error,
    /// with the error shape's cleaned documentation as the tag body.
    /// </summary>
    public static void WriteExceptionTag(CodeWriter writer, GenerationContext context, StructureShape error)
    {
        var exceptionName = ExceptionWriter.ToExceptionName(context.ToDotNetName(error.Id));
        writer.WriteLine($"""/// <exception cref="{context.Namespace}.Model.{exceptionName}">""");

        var cleaned = Cleanup(error.GetDocumentation());
        if (cleaned.Length > 0)
        {
            WriteCommentBlock(writer, cleaned);
        }

        writer.WriteLine("/// </exception>");
    }

    // A tag whose name doesn't open and close the same number of times (e.g. a lone <port>) is an
    // unescaped placeholder, not real markup, and breaks the doc comment's XML - so its angle
    // brackets get swapped for entities and it reads as literal text.
    private static string EscapeMismatchedTags(string documentation)
    {
        var counts = new Dictionary<string, (int Opens, int Closes)>();
        foreach (Match tag in TagRegex().Matches(documentation))
        {
            var name = tag.Groups["name"].Value;
            var count = counts.GetValueOrDefault(name);
            if (tag.Value[1] == '/')
            {
                count.Closes++;
            }
            else
            {
                count.Opens++;
            }

            counts[name] = count;
        }

        return TagRegex().Replace(documentation, tag =>
        {
            var (opens, closes) = counts[tag.Groups["name"].Value];
            return opens == closes ? tag.Value : $"&lt;{tag.Value[1..^1]}&gt;";
        });
    }

    private static string RemoveSnippets(string documentation, string startToken, string endToken)
    {
        var startPos = documentation.IndexOf(startToken, StringComparison.Ordinal);
        while (startPos != -1)
        {
            var closePos = documentation.IndexOf(endToken, startPos, StringComparison.Ordinal);
            documentation = documentation[..startPos] + documentation[(closePos + endToken.Length)..];
            startPos = documentation.IndexOf(startToken, StringComparison.Ordinal);
        }

        return documentation;
    }

    // Matches runs of whitespace (incl. the source doc's newlines and indentation).
    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespaceRegex();

    [GeneratedRegex("\n{3,}")]
    private static partial Regex NewlineRunRegex();

    // An opening or closing tag; the name is what gets balance-counted. A bare self-closing tag (<i/>,
    // <code/>) is stray markup that is complete on its own, so it is excluded rather than counted as an
    // unmatched open. A self-closing tag with attributes (<Accessibility value="caption"/>) is an XML
    // example in the prose and still gets counted, so it ends up escaped and reads as text.
    [GeneratedRegex(@"</?(?<name>[A-Za-z][\w-]*)(?=[\s/>])(?!\s*/>)[^>]*>")]
    private static partial Regex TagRegex();

    [GeneratedRegex("<c>(?<body>.*?)</c>")]
    private static partial Regex CodeSpanRegex();

    // A tag with a namespace-prefixed attribute, e.g. xmlns:xsi="..." or xsi:type="...".
    [GeneratedRegex(@"<[A-Za-z][^>]*\s[\w-]+:[\w-]+\s*=")]
    private static partial Regex PrefixedAttributeRegex();

    // An '&' not followed by an entity reference like "amp;" or "#150;".
    [GeneratedRegex(@"&(?![#\w]+;)")]
    private static partial Regex BareAmpersandRegex();

    // A '<' not followed by a tag name or '/'.
    [GeneratedRegex(@"<(?![A-Za-z/])")]
    private static partial Regex BareLessThanRegex();

    // "<p [^>]*>" matches a <p> tag carrying extra attributes (e.g. <p class='title'>).
    [GeneratedRegex("<p [^>]*>")]
    private static partial Regex PTagRegex();

    // Strips <fullname>, <function>, and <br> tags that carry attributes (the .Replace calls above only match the bare forms).
    [GeneratedRegex("<fullname [^>]*>|<function [^>]*>|<br [^>]*>")]
    private static partial Regex TagsRegex();

    // Builds a regex matching <tag ...>content</tag> (attributes tolerated, content captured in
    // group 1). Non-greedy so adjacent same-tag runs each match individually.
    private static Regex InlineTagRegex(string tag) => new($"<{tag}(?:\\s[^>]*)?>(.*?)</{tag}>", RegexOptions.IgnoreCase);

    // <a ...href="url"...>text</a>: group 1 = href, group 2 = link text.
    [GeneratedRegex("""<a\s+[^>]*?href\s*=\s*["']([^"']*)["'][^>]*>(.*?)</a>""", RegexOptions.IgnoreCase)]
    private static partial Regex AnchorRegex();

    // <li ...>text</li> (the closing tag is optional; some docs omit it before the next <li>).
    [GeneratedRegex("<li(?:\\s[^>]*)?>(.*?)(?:</li>|(?=<li)|(?=</[uo]l>))", RegexOptions.IgnoreCase)]
    private static partial Regex ListItemRegex();

    // Paragraph boundaries: opening or closing <p> (attributes tolerated).
    [GeneratedRegex("</?p(?:\\s[^>]*)?>", RegexOptions.IgnoreCase)]
    private static partial Regex ParagraphRegex();

    // <br> in its authored forms (<br>, <br/>, <br />, attributed).
    [GeneratedRegex("<br(?:\\s[^>]*)?/?>", RegexOptions.IgnoreCase)]
    private static partial Regex BrTagRegex();

    // <pre>...</pre> (optionally wrapping <code>), captured with its internal newlines intact.
    [GeneratedRegex("<pre(?:\\s[^>]*)?>\\s*(?:<code[^>]*>)?(.*?)(?:</code>)?\\s*</pre>", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex PreBlockRegex();

    // The private-use-area placeholders holding stashed <pre> blocks, plus any surrounding spaces.
    [GeneratedRegex(" *(\uE000[0-9]+\uE001) *")]
    private static partial Regex PrePlaceholderRegex();

    // Unwraps the known structural/container tags, leaving inner text. Allowlisted rather than
    // "any tag" so an unanticipated tag survives as literal text (nuget.org escapes raw HTML, so a
    // stray <foo> displays as-is) instead of being silently deleted along with its content.
    [GeneratedRegex("</?(?:ul|ol|li|dl|dt|dd|pre|fullname|note|important|a|p|br)(?:\\s[^>]*)?/?>", RegexOptions.IgnoreCase)]
    private static partial Regex ResidualTagRegex();
}
