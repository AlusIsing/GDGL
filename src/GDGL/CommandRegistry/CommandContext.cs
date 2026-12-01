namespace GDGL.CommandRegistry;

public sealed class CommandContext
{
    public TextWriter Output { get; }

    public object? Carrier { get; }

    public CommandContext(
        TextWriter? output = null,
        object? carrier = null)
    {
        Output = output ?? Console.Out;
        Carrier = carrier;
    }
}
