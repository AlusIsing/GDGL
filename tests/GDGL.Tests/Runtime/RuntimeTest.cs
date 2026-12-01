// Author: Alus
//
// Descript:
// Test script for GDGL.Language.Runtime.cs
//
// Warnning:
// Don't use Console.Write
// Use Logger.WriteLine for print information
//

namespace GDGL.Tests.Language;

using GDGL.Language;
using GDGL.Language.AST;
using GDGL.CommandSet;
using GDGL.Runtime;
using GDGL.CommandRegistry;

using Superpower;

using Xunit.Abstractions;
using Superpower.Model;

public class RuntimeTests
{
    private readonly ITestOutputHelper Logger;
    
    private Tokenizer<TokenType> tokenizer;
    private Parser parser = new Parser();
    private CommandRegistry command_registry;
    private Interpreter interpreter;

    public RuntimeTests(ITestOutputHelper output)
    {
        Logger = output;
        
        tokenizer = Lexer.Build();

        command_registry = new CommandRegistry();

        CommandSet.Register(command_registry);

        interpreter = new Interpreter(command_registry, Console.Out);
    }

    [Fact]
    public void StatementsTest()
    {
        string input = "\n\ncharacter a1\n\na1 say \"abc\"\n\n";

        TokenList<TokenType> token_list = tokenizer.Tokenize(input);

        ASTNode ast = parser.Parse(token_list).Value;

        interpreter.Load(ast);

        interpreter.Run();
    }
}