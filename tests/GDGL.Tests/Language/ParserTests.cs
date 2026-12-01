// Author: Alus
//
// Descript:
// Test script for GDGL.Language.Parser.cs
//
// Warnning:
// Don't use Console.Write
// Use Logger.WriteLine for print information
//

namespace GDGL.Tests.Language;

using GDGL.Language;
using GDGL.Language.AST;

using Superpower;
using Superpower.Model;
using Xunit.Abstractions;

public class ParserTests
{
    private readonly ITestOutputHelper Logger;
    

    private Tokenizer<TokenType> tokenizer;
    
    private Parser parser = new Parser();

    public ParserTests(ITestOutputHelper output)
    {
        Logger = output;

        tokenizer = Lexer.Build();
    }

    [Fact]
    public void OneLineExpressionTest()
    {
        string input = "character a1";

        TokenList<TokenType> token_list = tokenizer.Tokenize(input);

        ASTNode ast = parser.Parse(token_list).Value;

        foreach (Token<TokenType> token in token_list)
        {
            Logger.WriteLine(
                $"Kind: {token.Kind,-12} Token: {token}"
            );
        }
    }

    [Fact]
    public void MultipleLineExpressionTest()
    {
        string input = "character a1\na1 say \"abc\"";

        TokenList<TokenType> token_list = tokenizer.Tokenize(input);

        ASTNode ast = parser.Parse(token_list).Value;

        foreach (Token<TokenType> token in token_list)
        {
            Logger.WriteLine(
                $"Kind: {token.Kind,-12} Token: {token}"
            );
        }
    }
}