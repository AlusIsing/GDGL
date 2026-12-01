namespace GDGL.Runtime;

using GDGL.Language.AST;

public enum ExecutionState
{
    Idle,
    Ready,
    Running,
    WaitInput,
    Pause,
    Completed,
    Failed,
}

public class StateMachine
{
    IReadOnlyList<ASTNode> _statements = Array.Empty<ASTNode>();

    int _position;
    bool _loaded;

    public ExecutionState State { get; private set; } = ExecutionState.Idle;

    public int Position => _position;

    public int Count => _statements.Count;

    public bool HasNext => _position < _statements.Count;

    public ASTNode? Current => HasNext
        ? _statements[_position]
        : null;

    public void Load(IEnumerable<ASTNode> statements)
    {
        ArgumentNullException.ThrowIfNull(statements);

        _statements = statements.ToArray();
        _position = 0;
        _loaded = true;
        State = ExecutionState.Ready;
    }

    public ASTNode Advance()
    {
        if (!HasNext)
        {
            throw new RuntimeException("沒有可以執行的語句了");
        }

        ASTNode statement = _statements[_position++];

        State = ExecutionState.Running;

        return statement;
    }

    public void Complete()
    {
        State = ExecutionState.Completed;
    }

    public void Fail()
    {
        State = ExecutionState.Failed;
    }

    public void Reset()
    {
        _position = 0;

        if (!_loaded)
        {
            State = ExecutionState.Idle;
            return;
        }

        State = _statements.Count > 0
            ? ExecutionState.Ready
            : ExecutionState.Completed;
    }
}
