using System;
using System.Collections.Generic;
using System.Text;

namespace STL.Parser
{
    internal class Lexer
    {
        private static readonly string operatorChars = "+-*/()=<>!&|{},[]`";

        private static Dictionary<string, TokenType> operators;
        private readonly string input;
        private readonly List<Token> tokens = new List<Token>();
        private int pos;
        private readonly int length = 0;

        public Lexer(string input)
        {
            this.input = input;
            length = input.Length;

            operators = new Dictionary<string, TokenType>()
            {
                { "+", TokenType.Plus },
                {"-", TokenType.Minus},
                {"*", TokenType.Star },
                {"/", TokenType.Slash },
                {"(", TokenType.LParen },
                {")", TokenType.RParen },
                {"{", TokenType.LBrace },
                {"}", TokenType.RBrace },
                {"[", TokenType.LBracket },
                {"]", TokenType.RBracket },
                {"=", TokenType.EQ },
                {"<", TokenType.LT },
                {">", TokenType.GT },
                {",", TokenType.Comma },
                {"`", TokenType.Point },

                {"!", TokenType.EXCL },
                {"&", TokenType.AMP },
                {"|", TokenType.BAR },

                {"==", TokenType.EQEQ },
                {"!=", TokenType.EXCLEQ },
                {"<=", TokenType.LTEQ },
                {">=", TokenType.GTEQ },

                {"&&", TokenType.AMPAMP },
                {"||", TokenType.BARBAR }
            };
        }

        public List<Token> Tokenize()
        {
            while (pos < length)
            {
                char current = Peek(0);
                if (char.IsDigit(current))
                { 
                    TokenizeNumber(); 
                }
                else if (operatorChars.IndexOf(current) != -1)
                { 
                    TokenizeOperator(); 
                }
                else if (current == '#')
                {
                    Next();
                    TokenizeHEXNumber();
                }
                else if (char.IsLetter(current))
                {
                    TokenizeWord();
                }
                else if (current == '\"')
                {
                    TokenizeText();
                }
                else
                {
                    Next();
                }
            }
            
            return tokens;
        }
        private void TokenizeText()
        {
            Next(); // skip >"<
            StringBuilder buffer = new StringBuilder();
            char current = Peek(0);

            while (true)
            {
                if (current =='\\')
                {
                    current = Next();
                    switch (current) 
                    {
                        case '"': current = Next(); buffer.Append('"'); continue;
                        case 'n': current = Next(); buffer.Append('\n'); continue;
                        case 't': current = Next(); buffer.Append('\t'); continue;
                        default: buffer.Append('\\'); break;
                    }
                }
                if (current == '\"') break;
                buffer.Append(current);
                current = Next();
            }
            Next(); // skip >"<
            AddToken(TokenType.Text, buffer.ToString());
        }
        private void TokenizeWord()
        {
            StringBuilder buffer = new StringBuilder();
            char current = Peek(0);

            while (char.IsLetterOrDigit(current) || current == '_')
            {
                buffer.Append(current);
                current = Next();
            }
            switch (buffer.ToString())
            {
                case "write": AddToken(TokenType.Write); break;
                case "writeln": AddToken(TokenType.Writeln); break;
                case "if": AddToken(TokenType.If); break;
                case "else": AddToken(TokenType.Else); break;
                case "while": AddToken(TokenType.While); break;
                case "for": AddToken(TokenType.For); break;
                case "do": AddToken(TokenType.Do); break;
                case "break": AddToken(TokenType.Break); break;
                case "continue": AddToken(TokenType.Continue); break;
                case "function": AddToken(TokenType.Function); break;
                case "return": AddToken(TokenType.Return); break;
                case "import": AddToken(TokenType.Import); break;
                case "struct": AddToken(TokenType.Struct); break;
                case "null": AddToken(TokenType.Null); break;
                default:
                    AddToken(TokenType.Word, buffer.ToString());
                    break;
            }
            
        }

        private void TokenizeOperator()
        {
            char current = Peek(0);

            if (current == '/')
            {
                if (Peek(1) == '/')
                {
                    Next();
                    Next();
                    TokenizeComment();
                    return;
                }
                else if (Peek(1) == '*')
                {
                    Next();
                    Next();
                    TokenizeMultilineComment();
                    return;
                }
            }
            

            StringBuilder buffer = new StringBuilder();

            while (true)
            {
                string text = buffer.ToString();
                if (!operators.ContainsKey(text + current) && buffer.Length != 0)
                {
                    AddToken(operators[text]);
                    return;
                }
                buffer.Append(current);
                current = Next();

            }
        }

        private void TokenizeMultilineComment()
        {
            char current = Peek(0);
            while (true)
            {
                if (current == '\0')
                    throw new Exception("0c00009 >> missing close tag");
                if (current == '*' && Peek(1) == '/')
                    break;
                current = Next();
            }
            Next();
            Next();
        }

        private void TokenizeComment()
        {
            char current = Peek(0);
            while ("\r\n\0".IndexOf(current) == -1)
            {
                current = Next();
            }
        }

        private void TokenizeNumber()
        {
            StringBuilder buffer = new StringBuilder();
            char current = Peek(0);

            while (true)
            {
                if (current == ',')
                {
                    if (buffer.ToString().IndexOf(',') != -1)
                        throw new Exception("invalid![,]");
                }
                else if (!char.IsDigit(current))
                { 
                    break; 
                }
                buffer.Append(current);
                current = Next();
            }
            AddToken(TokenType.Number, buffer.ToString());
        }

        private void TokenizeHEXNumber()
        {
            StringBuilder buffer = new StringBuilder();
            char current = Peek(0);

            while (char.IsDigit(current) || "abcdf".IndexOf(char.IsLower(current).ToString()) != -1)
            {
                buffer.Append(current);
                current = Next();
            }
            AddToken(TokenType.HEX, buffer.ToString());
        }

        private char Next()
        {
            pos++;
            return Peek(0);
        }

        private char Peek(int relativePosition)
        {
            int position = pos + relativePosition;
            if (position >= length) return '\0';

            return input[position];
        }

        private void AddToken(TokenType type)
        {
            tokens.Add(new Token(type));
        }

        private void AddToken(TokenType type, string text)
        {
            tokens.Add(new Token(type, text));
        }
    }
}
