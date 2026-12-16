namespace SmithyDotNet.Generator.Writers.Schemas;

/// <summary>
/// The object initializer of a generated schema, built as name and value pairs. Member traits that only some members
/// have go in a group (<c>Json</c>, <c>Http</c>, <c>Streaming</c>), because <c>MemberSchema</c> holds one reference per
/// group and a member with none of a group pays nothing for it.
/// </summary>
internal sealed class SchemaInitializer
{
    private static readonly string[] GroupOrder = ["Json", "Http", "Streaming"];

    private readonly List<string> _properties = [];
    private readonly Dictionary<string, List<string>> _groups = new(StringComparer.Ordinal);

    public bool IsEmpty => _properties.Count == 0 && _groups.Count == 0;

    /// <summary>The ungrouped properties, as <c>Name = value</c>, for a schema written one property per line.</summary>
    public IReadOnlyList<string> Properties => _properties;

    public SchemaInitializer Add(string name, string value)
    {
        _properties.Add($"{name} = {value}");
        return this;
    }

    public SchemaInitializer Flag(string name, bool value) => value ? Add(name, "true") : this;

    public SchemaInitializer Text(string name, string? value) => value is null ? this : Add(name, CodeWriter.Literal(value));

    public SchemaInitializer Flag(string group, string name, bool value) => value ? AddToGroup(group, name, "true") : this;

    public SchemaInitializer Text(string group, string name, string? value) => value is null ? this : AddToGroup(group, name, CodeWriter.Literal(value));

    /// <summary>The initializer, with a leading space (<c> { A = 1, Http = new() { B = 2 } }</c>), or empty when there is nothing in it.</summary>
    public override string ToString()
    {
        if (IsEmpty)
        {
            return string.Empty;
        }

        var parts = new List<string>(_properties);
        foreach (var group in GroupOrder)
        {
            if (_groups.TryGetValue(group, out var properties))
            {
                parts.Add($"{group} = new() {{ {string.Join(", ", properties)} }}");
            }
        }
        return $" {{ {string.Join(", ", parts)} }}";
    }

    private SchemaInitializer AddToGroup(string group, string name, string value)
    {
        if (!GroupOrder.Contains(group))
        {
            throw new GeneratorException($"'{group}' is not a member trait group.");
        }
        if (!_groups.TryGetValue(group, out var properties))
        {
            properties = [];
            _groups[group] = properties;
        }
        properties.Add($"{name} = {value}");
        return this;
    }
}
