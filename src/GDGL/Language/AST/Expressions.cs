namespace GDGL.Language.AST;

public sealed class LiteralNode : ASTNode
{
    public DataType Type { get; }
    public object Value { get; }

    public LiteralNode(DataType type, object value)
    {
        Type = type;
        Value = value;
    }
}

public sealed class SayNode : ASTNode
{
    public string Speaker { get; }
    public IReadOnlyList<LiteralNode> Arguments { get; }

    public SayNode(
        string speaker,
        IEnumerable<LiteralNode> arguments)
    {
        Speaker = speaker;
        Arguments = arguments.ToArray();
    }
}
