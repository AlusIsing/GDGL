namespace GDGL.CommandRegistry;

public delegate object? CommandHandler(
    CommandContext context,
    IReadOnlyList<object?> arguments
);

public sealed class CommandInfo
{
    public string Name { get; }

    // 固定參數型別
    public IReadOnlyList<Type> ArgumentTypes { get; }

    // 可重複出現的參數型別
    public IReadOnlyList<Type> VariadicTypes { get; }

    public bool IsVariadic => VariadicTypes.Count > 0;

    public CommandHandler Handler { get; }

    internal CommandInfo(
        string name,
        IEnumerable<Type> argumentTypes,
        IEnumerable<Type> variadicTypes,
        CommandHandler handler)
    {
        Name = name;
        ArgumentTypes = argumentTypes.ToArray();
        VariadicTypes = variadicTypes.ToArray();
        Handler = handler;
    }
}

public class CommandRegistry
{
    readonly Dictionary<string, CommandInfo> _commands =
        new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyCollection<CommandInfo> Commands => _commands.Values;

    public void Register(
        string name,
        CommandHandler handler,
        params Type[] argumentTypes)
    {
        RegisterCore(
            name,
            handler,
            argumentTypes,
            Array.Empty<Type>()
        );
    }

    public void RegisterVariadic(
        string name,
        CommandHandler handler,
        Type[] argumentTypes,
        params Type[] variadicTypes)
    {
        if (variadicTypes.Length == 0)
        {
            throw new ArgumentException(
                "可變參數至少需要一種型別",
                nameof(variadicTypes)
            );
        }

        RegisterCore(
            name,
            handler,
            argumentTypes,
            variadicTypes
        );
    }

    public bool TryGet(string name, out CommandInfo? command)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return _commands.TryGetValue(name, out command);
    }

    public object? Execute(
        string name,
        CommandContext context,
        params object?[] arguments)
    {
        return Execute(
            name,
            context,
            (IReadOnlyList<object?>)arguments
        );
    }

    public object? Execute(
        string name,
        CommandContext context,
        IReadOnlyList<object?> arguments)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(arguments);

        if (!_commands.TryGetValue(name, out CommandInfo? command))
        {
            context.Output.WriteLine($"指令 '{name}' 尚未註冊");
            return null;
        }

        ValidateArguments(command, arguments);

        return command.Handler(context, arguments);
    }

    void RegisterCore(
        string name,
        CommandHandler handler,
        IEnumerable<Type> argumentTypes,
        IEnumerable<Type> variadicTypes)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(handler);
        ArgumentNullException.ThrowIfNull(argumentTypes);
        ArgumentNullException.ThrowIfNull(variadicTypes);

        if (_commands.ContainsKey(name))
        {
            throw new CommandException(
                $"指令 '{name}' 已經註冊過了"
            );
        }

        _commands.Add(
            name,
            new CommandInfo(
                name,
                argumentTypes,
                variadicTypes,
                handler
            )
        );
    }

    static void ValidateArguments(
        CommandInfo command,
        IReadOnlyList<object?> arguments)
    {
        if (arguments.Count < command.ArgumentTypes.Count)
        {
            throw new CommandException(
                $"指令 '{command.Name}' 需要至少 "
                + $"{command.ArgumentTypes.Count} 個參數，"
                + $"但只收到 {arguments.Count} 個"
            );
        }

        for (int i = 0; i < command.ArgumentTypes.Count; i++)
        {
            if (!Matches(command.ArgumentTypes[i], arguments[i]))
            {
                throw new CommandException(
                    $"指令 '{command.Name}' 的第 {i + 1} 個參數"
                    + $"型別必須是 {command.ArgumentTypes[i].Name}"
                );
            }
        }

        if (!command.IsVariadic
            && arguments.Count > command.ArgumentTypes.Count)
        {
            throw new CommandException(
                $"指令 '{command.Name}' 只接受 "
                + $"{command.ArgumentTypes.Count} 個參數，"
                + $"但收到 {arguments.Count} 個"
            );
        }

        for (int i = command.ArgumentTypes.Count;
             i < arguments.Count;
             i++)
        {
            bool matched = false;

            foreach (Type type in command.VariadicTypes)
            {
                if (Matches(type, arguments[i]))
                {
                    matched = true;
                    break;
                }
            }

            if (!matched)
            {
                string types = string.Join(
                    "、",
                    command.VariadicTypes.Select(type => type.Name)
                );

                throw new CommandException(
                    $"指令 '{command.Name}' 的第 {i + 1} 個參數"
                    + $"型別必須是 {types} 其中之一"
                );
            }
        }
    }

    static bool Matches(Type expected, object? value)
    {
        if (value is null)
        {
            return !expected.IsValueType
                || Nullable.GetUnderlyingType(expected) is not null;
        }

        return expected.IsInstanceOfType(value);
    }
}
