namespace SmithyDotNet.Generator.Generation.Schemas;

/// <summary>
/// Checks the traits the generated schemas carry as text, so a malformed one fails generation. The runtime parses a URI
/// pattern and a host prefix without checking them, so these are the only checks they get.
/// </summary>
public static class SchemaTraitValidator
{
    /// <summary>An <c>http</c> trait: a method, and a URI that starts with '/' whose labels are whole path segments.</summary>
    public static void ValidateHttpPattern(string operation, string method, string uri)
    {
        if (string.IsNullOrEmpty(method))
        {
            throw Invalid(operation, "http", "the HTTP method is empty");
        }
        if (string.IsNullOrEmpty(uri) || uri[0] != '/')
        {
            throw Invalid(operation, "http", $"the URI pattern '{uri}' does not start with '/'");
        }

        var queryStart = uri.IndexOf('?');
        var path = queryStart < 0 ? uri : uri.Substring(0, queryStart);
        if (queryStart >= 0 && uri.IndexOf('{', queryStart) >= 0)
        {
            throw Invalid(operation, "http", $"the URI pattern '{uri}' has a label in its query string");
        }

        var names = new HashSet<string>(StringComparer.Ordinal);
        var greedy = false;
        foreach (var segment in path.Split('/'))
        {
            var open = segment.IndexOf('{');
            var close = segment.IndexOf('}');
            if (open < 0 && close < 0)
            {
                continue;
            }
            // Smithy: a label spans a whole path segment.
            if (open != 0 || close != segment.Length - 1 || segment.IndexOf('{', 1) >= 0)
            {
                throw Invalid(operation, "http", $"the URI pattern '{uri}' has a label that is not a whole path segment: '{segment}'");
            }

            var isGreedy = segment.Length > 2 && segment[segment.Length - 2] == '+';
            var name = segment.Substring(1, segment.Length - (isGreedy ? 3 : 2));
            if (name.Length == 0)
            {
                throw Invalid(operation, "http", $"the URI pattern '{uri}' has an empty label");
            }
            if (isGreedy && greedy)
            {
                throw Invalid(operation, "http", $"the URI pattern '{uri}' has more than one greedy label");
            }
            if (!names.Add(name))
            {
                throw Invalid(operation, "http", $"the URI pattern '{uri}' repeats the label '{name}'");
            }
            greedy |= isGreedy;
        }
    }

    /// <summary>An <c>endpoint</c> trait's host prefix: balanced braces around non-empty, unnested label names.</summary>
    public static void ValidateHostPrefix(string operation, string template)
    {
        var i = 0;
        while (i < template.Length)
        {
            var c = template[i];
            if (c == '}')
            {
                throw Invalid(operation, "endpoint", $"the host prefix '{template}' has an unmatched '}}'");
            }
            if (c != '{')
            {
                i++;
                continue;
            }

            var close = template.IndexOf('}', i + 1);
            if (close < 0)
            {
                throw Invalid(operation, "endpoint", $"the host prefix '{template}' has an unmatched '{{'");
            }
            var name = template.Substring(i + 1, close - i - 1);
            if (name.Length == 0 || name.IndexOf('{') >= 0)
            {
                throw Invalid(operation, "endpoint", $"the host prefix '{template}' has an empty or nested label");
            }
            i = close + 1;
        }
    }

    private static GeneratorException Invalid(string operation, string trait, string problem) =>
        new($"[{operation}] Invalid {trait} trait: {problem}.");
}
