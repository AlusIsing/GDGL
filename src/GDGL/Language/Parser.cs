namespace GDGL.Language;

using Superpower;
using Superpower.Model;
using Superpower.Parsers;

using GDGL.Language.AST;

public class Parser
{
    // 物件類型
    readonly TokenListParser<TokenType, ObjectType> ObjectTypeParser;

    // 資料類型
    readonly TokenListParser<TokenType, LiteralNode> DataTypeParser;

    // 宣告
    readonly TokenListParser<TokenType, ASTNode> Declaration;

    // 賦值
    readonly TokenListParser<TokenType, ASTNode> Assignment;

    // 表達式
    readonly TokenListParser<TokenType, ASTNode> Expression;

    // 單一語句
    readonly TokenListParser<TokenType, ASTNode> Statement;

    // 換行
    readonly TokenListParser<TokenType, Token<TokenType>[]> NLS;

    // 單一語句（含換行）
    readonly TokenListParser<TokenType, ASTNode> StatementLine;

    // 語句列表
    readonly TokenListParser<TokenType, StmtsNode> Stmts;

    // 完整解析器
    public readonly TokenListParser<TokenType, StmtsNode> Script;

    // 以 ASTNode 形式回傳的解析入口
    public readonly TokenListParser<TokenType, ASTNode> Parse;

    public Parser()
    {
        ObjectTypeParser =
            Token.EqualTo(TokenType.CHARACTER).Value(ObjectType.Character)
                .Or(Token.EqualTo(TokenType.IMAGE).Value(ObjectType.Image));

        DataTypeParser =
            Token.EqualTo(TokenType.INTEGER)
                .Apply(Numerics.IntegerInt32)
                .Select(n => new LiteralNode(DataType.Integer, n))
                .Or(
                    Token.EqualTo(TokenType.STRING)
                        .Apply(QuotedString.CStyle)
                        .Select(s => new LiteralNode(DataType.String, s))
                );

        Declaration =
            (from objectType in ObjectTypeParser
             from name in Token.EqualTo(TokenType.IDENTIFIER)
             select (ASTNode)new DeclarationNode(
                 objectType,
                 name.ToStringValue()
             ));

        Assignment =
            (
                from target in Token.EqualTo(TokenType.IDENTIFIER)
                from possessive in Token.EqualTo(TokenType.POSSESSIVE)
                from property in Token.EqualTo(TokenType.IDENTIFIER)
                from value in DataTypeParser
                select (ASTNode)new AssignmentNode(
                    target.ToStringValue(),
                    property.ToStringValue(),
                    value
                )
            );

        Expression =
            (
                from speaker in Token.EqualTo(TokenType.IDENTIFIER)
                from colon in Token.EqualTo(TokenType.COLON)
                from args in DataTypeParser.AtLeastOnce()
                select (ASTNode)new SayNode(
                    speaker.ToStringValue(),
                    args
                )
            );

        Statement =
            Declaration.Try()
                .Or(Assignment.Try())
                .Or(Expression);

        NLS = Token.EqualTo(TokenType.NL).AtLeastOnce();

        StatementLine =
            (
                from statement in Statement
                from nls in NLS
                select statement
            )
            .Try();

        Stmts =
            StatementLine.Many()
                .Then(
                        lines =>
                            Statement
                            .Select(last => new StmtsNode(lines.Append(last)))
                            .OptionalOrDefault(new StmtsNode(lines))
                    );

        Script =
            Token.EqualTo(TokenType.NL).Many()
                .IgnoreThen(Stmts)
                .AtEnd();

        Parse = Script.Select(script => (ASTNode)script);
    }
}
