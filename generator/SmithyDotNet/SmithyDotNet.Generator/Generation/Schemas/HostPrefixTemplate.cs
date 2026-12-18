namespace SmithyDotNet.Generator.Generation.Schemas;

/// <summary>A host prefix template split into the text around its labels and the input member each label names.</summary>
/// <param name="Literals">The text before the first label, between labels and after the last: one more than there are labels.</param>
/// <param name="Labels">The index of each label's member in the input, in template order.</param>
public sealed record SplitHostPrefix(IReadOnlyList<string> Literals, IReadOnlyList<int> Labels);

public static class HostPrefixTemplate
{
    /// <summary>
    /// Splits a template such as <c>{AccountId}-{Region}.</c>, so the runtime parses nothing. The braces were checked by
    /// <see cref="SchemaTraitValidator.ValidateHostPrefix"/>; a label that isn't an input member fails generation.
    /// </summary>
    public static SplitHostPrefix Split(string operation, string template, List<string> inputMembers)
    {
        var literals = new List<string>();
        var labels = new List<int>();
        var position = 0;
        while (true)
        {
            var open = template.IndexOf('{', position);
            if (open < 0)
            {
                literals.Add(template[position..]);
                return new SplitHostPrefix(literals, labels);
            }

            literals.Add(template[position..open]);
            var close = template.IndexOf('}', open);
            var name = template[(open + 1)..close];
            var index = inputMembers.IndexOf(name);
            if (index < 0)
            {
                throw new GeneratorException($"Operation '{operation}' names host prefix label '{name}', which is not a member of its input.");
            }
            labels.Add(index);
            position = close + 1;
        }
    }
}
