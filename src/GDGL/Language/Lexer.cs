namespace GDGL.Language;

using Superpower;
using Superpower.Model;
using Superpower.Parsers;
using Superpower.Tokenizers;

public static class Lexer
{
    public static Tokenizer<TokenType> Build()
    {
        return new TokenizerBuilder<TokenType>()
            // ignore white space and Tab but keep new line
            .Ignore(
                Character.EqualTo(' ')
                    .Or(Character.EqualTo('\t'))
                    .AtLeastOnce()
            )
            .Match(QuotedString.CStyle, TokenType.String) // String
            .Match(Numerics.Natural, TokenType.Integer)
            // reserved words must define before Identifier
            .Match(Keyword("character"), TokenType.CHARACTER)
            .Match(Keyword("image"), TokenType.IMAGE)
            .Match(Keyword("set"), TokenType.SET)
            .Match(Keyword("say"), TokenType.SAY)
            .Match(Identifier.CStyle, TokenType.Identifier)
            .Match( // New Line (support for LF, CRLF and CR)
                Span.EqualTo("\r\n").Try()
                    .Or(Span.EqualTo("\n"))
                    .Or(Span.EqualTo("\r")),
                TokenType.NL
            )
            .Build();
    }

    // Match a whole word so that "character1" is still an identifier
    static TextParser<TextSpan> Keyword(string keyword)
    {
        return Span.MatchedBy(
            Span.EqualToIgnoreCase(keyword)
                .IgnoreThen(
                    Parse.Not(
                        Character.Matching(
                            c => char.IsLetterOrDigit(c) || c == '_',
                            "identifier character"
                        )
                    )
                )
        );
    }
}
