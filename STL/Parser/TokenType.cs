namespace STL.Parser
{
    public enum TokenType
    {
        Number,
        HEX,
        Word,
        Text,
        Null,

        Write,
        Writeln,
        If,
        Else,
        While,
        For,
        Do,
        Break,
        Continue,
        Function,
        Return,
        Import,
        Struct,

        Plus,
        Minus,
        Star,
        Slash,
        EQ,
        EQEQ,
        EXCL,
        EXCLEQ,
        LT,
        LTEQ,
        GT,
        GTEQ,

        LParen,
        RParen,
        LBrace,
        RBrace,
        LBracket,
        RBracket,
        Comma,
        Point,

        BAR,
        BARBAR,
        AMP,
        AMPAMP,
        EOF
    }
}
