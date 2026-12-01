namespace GDGL.CommandRegistry;

public class CommandException : Exception
{
    public CommandException(string message)
        : base(message)
    {
    }
}
