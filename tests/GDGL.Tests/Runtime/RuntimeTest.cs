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
        
    public RuntimeTests(ITestOutputHelper output)
    {
        Logger = output;
    }

    [Fact]
    public void StatementsTest()
    {
        string input = "\n\ncharacter a1\n\na1 : \"abc\"\n\n";

        Interpreter interpreter = new Interpreter();

        interpreter.LoadFromString(input);

        interpreter.Run();
    }
}