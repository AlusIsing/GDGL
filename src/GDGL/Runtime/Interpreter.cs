namespace GDGL.Runtime;

using GDGL.Language.AST;
using GDGL.CommandRegistry;
using Superpower;
using GDGL.Language;
using Superpower.Model;

public class Interpreter
{
    Tokenizer<TokenType> tokenizer = Lexer.Build();
    Parser parser = new Parser();
    public CommandRegistry Registry = new CommandRegistry();
    readonly SymbolTable _symbols = new();
    readonly StateMachine _state = new();
    readonly CommandContext _context;

    public Interpreter(
        CommandRegistry? registry = null,
        TextWriter? output = null,
        object? carrier = null)
    {
        if (registry is not null)
        {
            Registry = registry;
        }

        _context = new CommandContext(output, carrier);
    }

    public SymbolTable Symbols => _symbols;

    public StateMachine State => _state;

    public CommandContext Context => _context;

    public void Load(StmtsNode script)
    {
        ArgumentNullException.ThrowIfNull(script);

        _symbols.Clear();
        _state.Load(script.Statements);
    }

    public void LoadFromString(string script)
    {
        TokenList<TokenType> tokens = tokenizer.Tokenize(script);
        ASTNode ast = parser.Parse(tokens).Value;
        LoadFromAST(ast);
    }

    public void LoadFromAST(ASTNode script)
    {
        if (script is not StmtsNode stmts)
        {
            throw new ArgumentException(
                "腳本根節點必須是 StmtsNode",
                nameof(script)
            );
        }

        Load(stmts);
    }

    public void Run()
    {
        if (_state.State == ExecutionState.Idle)
        {
            throw new RuntimeException("尚未載入任何腳本");
        }

        if (_state.State == ExecutionState.Failed)
        {
            throw new RuntimeException("腳本執行失敗，請先重設");
        }

        try
        {
            while (_state.HasNext)
            {
                Execute(_state.Advance());
            }

            _state.Complete();
        }
        catch
        {
            _state.Fail();
            throw;
        }
    }

    public bool Step()
    {
        if (_state.State == ExecutionState.Idle)
        {
            throw new RuntimeException("尚未載入任何腳本");
        }

        if (_state.State == ExecutionState.Failed)
        {
            throw new RuntimeException("腳本執行失敗，請先重設");
        }

        if (!_state.HasNext)
        {
            _state.Complete();
            return false;
        }

        try
        {
            Execute(_state.Advance());

            if (!_state.HasNext)
            {
                _state.Complete();
            }

            return true;
        }
        catch
        {
            _state.Fail();
            throw;
        }
    }

    public void Reset()
    {
        _symbols.Clear();
        _state.Reset();
    }

    void Execute(ASTNode statement)
    {
        switch (statement)
        {
            case DeclarationNode declaration:
                ExecuteDeclaration(declaration);
                break;

            case AssignmentNode assignment:
                ExecuteAssignment(assignment);
                break;

            case SayNode say:
                ExecuteSay(say);
                break;

            default:
                throw new RuntimeException(
                    $"不支援的 AST 節點：{statement.GetType().Name}"
                );
        }
    }

    void ExecuteDeclaration(DeclarationNode declaration)
    {
        if (_symbols.Contains(declaration.Name))
        {
            throw new RuntimeException(
                $"識別字 '{declaration.Name}' 已經被宣告過了"
            );
        }

        _symbols.Declare(declaration.Name, declaration.ObjectType);

        Dispatch(
            declaration.ObjectType == ObjectType.Character
                ? CommandNames.Character
                : CommandNames.Image,
            new object?[] { declaration.Name }
        );
    }

    void ExecuteAssignment(AssignmentNode assignment)
    {
        if (!_symbols.TryGet(assignment.Target, out Symbol symbol))
        {
            throw new RuntimeException(
                $"識別字 '{assignment.Target}' 必須先被宣告"
            );
        }

        symbol.Properties[assignment.Property] = assignment.Value.Value;

        Dispatch(
            CommandNames.Set,
            new object?[]
            {
                assignment.Target,
                assignment.Property,
                assignment.Value.Value,
            }
        );
    }

    void ExecuteSay(SayNode say)
    {
        if (!_symbols.Contains(say.Speaker))
        {
            throw new RuntimeException(
                $"識別字 '{say.Speaker}' 必須先被宣告"
            );
        }

        object?[] arguments = new object?[say.Arguments.Count + 1];

        arguments[0] = say.Speaker;

        for (int i = 0; i < say.Arguments.Count; i++)
        {
            arguments[i + 1] = say.Arguments[i].Value;
        }

        Dispatch(CommandNames.Say, arguments);
    }

    void Dispatch(string command, IReadOnlyList<object?> arguments)
    {
        Registry?.Execute(command, _context, arguments);
    }
}
