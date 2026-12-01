namespace GDGL.CommandSet;

using GDGL.CommandRegistry;

public static class CommandSet
{
    public static void Register(CommandRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);

        registry.Register(
            CommandNames.Character,
            HandleCharacter,
            typeof(string)
        );

        registry.Register(
            CommandNames.Image,
            HandleImage,
            typeof(string)
        );

        registry.Register(
            CommandNames.Set,
            HandleSet,
            typeof(string),
            typeof(string),
            typeof(object)
        );

        registry.RegisterVariadic(
            CommandNames.Say,
            HandleSay,
            new[] { typeof(string) },
            typeof(int),
            typeof(string)
        );
    }

    static object? HandleCharacter(
        CommandContext context,
        IReadOnlyList<object?> arguments)
    {
        context.Output.WriteLine($"[character] {arguments[0]}");

        return null;
    }

    static object? HandleImage(
        CommandContext context,
        IReadOnlyList<object?> arguments)
    {
        context.Output.WriteLine($"[image] {arguments[0]}");

        return null;
    }

    static object? HandleSet(
        CommandContext context,
        IReadOnlyList<object?> arguments)
    {
        context.Output.WriteLine(
            $"[set] {arguments[0]}.{arguments[1]} = {arguments[2]}"
        );

        return null;
    }

    static object? HandleSay(
        CommandContext context,
        IReadOnlyList<object?> arguments)
    {
        string message = string.Join(" ", arguments.Skip(1));

        context.Output.WriteLine($"{arguments[0]}: {message}");

        return null;
    }
}
