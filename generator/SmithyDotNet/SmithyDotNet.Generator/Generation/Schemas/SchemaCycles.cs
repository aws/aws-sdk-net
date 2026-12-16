using SmithyDotNet.Generator.Model;
using SmithyDotNet.Generator.Model.Shapes;

namespace SmithyDotNet.Generator.Generation.Schemas;

/// <summary>
/// The cycles in a service's structure graph, for the generated schemas. A schema is a static field initialized on the
/// type's first use, so a schema whose initializer reads a schema on the same cycle (itself included) would read a field
/// that is still null; those references are emitted lazily. Everything else is read directly.
/// </summary>
public static class SchemaCycles
{
    /// <summary>
    /// The strongly connected component of every structure (unions included): two structures share one exactly when
    /// each reaches the other through members, list elements or map values.
    /// </summary>
    public static IReadOnlyDictionary<ShapeId, int> Components(IReadOnlyDictionary<ShapeId, Shape> shapes)
    {
        // Tarjan's algorithm, iterative: a deep reference chain (ec2) would overflow the stack recursively.
        var order = new Dictionary<ShapeId, int>();
        var low = new Dictionary<ShapeId, int>();
        var onStack = new HashSet<ShapeId>();
        var stack = new Stack<ShapeId>();
        var components = new Dictionary<ShapeId, int>();
        var work = new Stack<(ShapeId Node, IEnumerator<ShapeId> Edges)>();
        var componentCount = 0;

        void Visit(ShapeId node)
        {
            order[node] = low[node] = order.Count;
            stack.Push(node);
            onStack.Add(node);
            work.Push((node, References(shapes, (StructureShape)shapes[node]).GetEnumerator()));
        }

        foreach (var root in shapes.Where(entry => entry.Value is StructureShape).Select(entry => entry.Key))
        {
            if (order.ContainsKey(root))
            {
                continue;
            }

            Visit(root);
            while (work.Count > 0)
            {
                var (node, edges) = work.Peek();
                if (edges.MoveNext())
                {
                    var next = edges.Current;
                    if (!order.ContainsKey(next))
                    {
                        Visit(next);
                    }
                    else if (onStack.Contains(next))
                    {
                        low[node] = Math.Min(low[node], order[next]);
                    }
                    continue;
                }

                work.Pop();
                if (work.Count > 0)
                {
                    var parent = work.Peek().Node;
                    low[parent] = Math.Min(low[parent], low[node]);
                }
                if (low[node] == order[node])
                {
                    ShapeId member;
                    do
                    {
                        member = stack.Pop();
                        onStack.Remove(member);
                        components[member] = componentCount;
                    }
                    while (member != node);
                    componentCount++;
                }
            }
        }

        return components;
    }

    // The structures a structure's members reach directly or through collections. Prelude targets are not in the
    // service's shapes and are never structures.
    private static IEnumerable<ShapeId> References(IReadOnlyDictionary<ShapeId, Shape> shapes, StructureShape structure)
    {
        foreach (var member in structure.Members.Values)
        {
            var target = member.Target;
            while (shapes.TryGetValue(target, out var shape))
            {
                if (shape is StructureShape)
                {
                    yield return target;
                    break;
                }
                if (shape is ListShape list)
                {
                    target = list.Member.Target;
                }
                else if (shape is MapShape map)
                {
                    target = map.Value.Target;
                }
                else
                {
                    break;
                }
            }
        }
    }
}
