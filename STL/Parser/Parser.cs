using STL.Expressions;
using STL.LIb;
using STL.Statements;
using System;
using System.Collections.Generic;

namespace STL.Parser
{
    internal class Parser
    {
        private readonly List<Token> tokens;
        private int pos;
        private readonly int size;

        private readonly Token EOF = new Token(TokenType.EOF);

        public Parser(List<Token> tokens)
        {
            this.tokens = tokens;
            size = tokens.Count;
        }

        public Statement Parse()
        {
            BlockStatement statements = new BlockStatement();
            while (!Match(TokenType.EOF))
            {
                statements.Add(StatementOrBlock());
            }

            return statements;
        }

        private Statement Block()
        {
            BlockStatement blockStatement = new BlockStatement();
            Consume(TokenType.LBrace);
            while (!Match(TokenType.RBrace))
            {
                blockStatement.Add(Statement());
            }
            return blockStatement;
        }

        private Statement StatementOrBlock()
        {
            if (Get(0).GetTokenType() == TokenType.LBrace) return Block();
            return Statement();
        }
        
        private Statement Statement()
        {
            if (Match(TokenType.Write))
                return new WriteStatement(Expression());
            if (Match(TokenType.Writeln))
                return new WriteLineStatement(Expression());
            if (Match(TokenType.If))
                return IfElse();
            if (Match(TokenType.While))
                return WhileStatement();
            if (Match(TokenType.Do))
                return DoWhileStatement();
            if (Match(TokenType.For))
                return ForStatement();
            if (Match(TokenType.Break))
                return new BreakStatement();
            if (Match(TokenType.Continue))
                return new ContinueStatement();
            if (Match(TokenType.Function))
                return FunctionalDefineStatement();
            if (Match(TokenType.Return))
                return new ReturnStatement(Expression());
            if (Match(TokenType.Import))
                return ImportStatement();
            if (Match(TokenType.Struct))
                return StructAssigmentStatement();
            if (Get(0).GetTokenType() == TokenType.Word && Get(1).GetTokenType() == TokenType.LParen)
            {
                return new FunctionalStatement(FunctionalExpression());
            }
            return AssigmentStatement();
        }
        
        private Statement AssigmentStatement()
        {
            Token current = Get(0);

            //Console.WriteLine(Get(0).GetTokenType() + " "  + Get(1).GetTokenType());
            if (current.GetTokenType() == TokenType.Word && Get(1).GetTokenType() == TokenType.EQ)
            {
                Consume(TokenType.Word);
                string variable = current.GetText();
                Consume(TokenType.EQ);
                return new AssigmentStatement(variable, Expression());
            }
            if (current.GetTokenType() == TokenType.Word && Get(1).GetTokenType() == TokenType.LBracket)
            {
                Consume(TokenType.Word);
                string variable = current.GetText();
                Consume(TokenType.LBracket);
                Expression index = Expression();
                Consume(TokenType.RBracket);
                Consume(TokenType.EQ);
                return new ArrayAssigmentStatement(variable, index, Expression());
            }
            if (current.GetTokenType() == TokenType.Word && Get(1).GetTokenType() == TokenType.Point)
            {
                string structName = Consume(TokenType.Word).GetText();
                Consume(TokenType.Point);
                string valueName = Consume(TokenType.Word).GetText();
                Consume(TokenType.EQ);

                return new StructValueAssigmentStatement(structName, valueName, Expression());
            }
            return StructAssigmentStatement();
        }

        private Statement StructAssigmentStatement()
        {
            string structName;
            List<string> valuesNames = new List<string>();
            List<Expression> values = new List<Expression>();
            Dictionary<string, Expression> elements = new Dictionary<string, Expression>();

            if (Get(0).GetTokenType() == TokenType.Word && Get(1).GetTokenType() == TokenType.LBrace)
            {
                structName = Consume(TokenType.Word).GetText();
                Consume(TokenType.LBrace);

                while (!Match(TokenType.RBrace))
                {
                    valuesNames.Add(Consume(TokenType.Word).GetText());
                    Consume(TokenType.EQ);
                    values.Add(Expression());
                }
            }
            else
            {
                throw new Exception("0c30000");
            }
            for (int i = 0; i < values.Count; i++)
            {
                elements.Add(valuesNames[i], values[i]);
            }

            return new StructAssigmentStatement(structName, valuesNames, elements);
        }
        
        private Statement IfElse()
        {
            Expression conditional = Expression();
            Statement ifStatement = StatementOrBlock();
            Statement elseStatement;
            if (Match(TokenType.Else))
            {
                elseStatement = StatementOrBlock();
            }
            else
            {
                elseStatement = null;
            }
            return new IfStatement(conditional, ifStatement, elseStatement);
        }

        private Statement WhileStatement()
        {
            Expression conditional = Expression();
            Statement whileStatement = StatementOrBlock();
            return new WhileStatement(conditional, whileStatement);
        }

        private Statement DoWhileStatement()
        {
            Statement whileStatement = StatementOrBlock();
            Consume(TokenType.While);
            Expression conditional = Expression();
            return new DoWhileStatement(conditional, whileStatement);
        }

        private Statement ForStatement()
        {
            Statement initialization = AssigmentStatement();
            Expression termination = Expression();
            Statement increment = AssigmentStatement();
            Statement statement = StatementOrBlock();
            return new ForStatement(initialization, termination, increment, statement);
        }

        private Statement ImportStatement()
        {
            string type = Consume(TokenType.Word).GetText();
            string dir = Consume(TokenType.Word).GetText();
            return new ImportStatement(type, dir);
        }

        private FunctionDefineStatement FunctionalDefineStatement()
        {
            string name = Consume(TokenType.Word).GetText();
            Consume(TokenType.LParen);
            List<string> argNames = new List<string>();
            while (!Match(TokenType.RParen))
            {
                argNames.Add(Consume(TokenType.Word).GetText());
                Match(TokenType.Comma);
            }
            Statement body = StatementOrBlock();
            return new FunctionDefineStatement(name, argNames, body);
        }

        private Expression FunctionalExpression()
        {
            string name = Consume(TokenType.Word).GetText();
            Consume(TokenType.LParen);
            FunctionalExpression function = new FunctionalExpression(name);
            while (!Match(TokenType.RParen))
            {
                function.AddArguments(Expression());
                Match(TokenType.Comma);
            }
            return function;
        }

        private Expression Element()
        {
            string variable = Consume(TokenType.Word).GetText();
            Consume(TokenType.LBracket);
            Expression index = Expression();
            Consume(TokenType.RBracket);
            return new ArrayAccesExpression(variable, index);
        }

        private Expression Expression()
        {
            return LogicalOR();
        }

        private Expression LogicalOR()
        {
            Expression result = LogicalAND(); ;

            while (true)
            {
                if (Match(TokenType.BARBAR))
                {
                    result = new ConditionalExpression(Expressions.ConditionalExpression.Operator.Or, result, LogicalAND());
                    continue;
                }
                break;
            }
            
            return result;
        }

        private Expression LogicalAND()
        {
            Expression result = Equality(); ;

            while (true)
            {
                if (Match(TokenType.AMPAMP))
                {
                    result = new ConditionalExpression(Expressions.ConditionalExpression.Operator.And, result, LogicalAND());
                    continue;
                }
                break;
            }
            return result;
        }

        private Expression Equality()
        {
            Expression result = ConditionalExpression();

            if (Match(TokenType.EQEQ))
            {
                return result = new ConditionalExpression(Expressions.ConditionalExpression.Operator.Equals, result, ConditionalExpression());
            }
            if (Match(TokenType.EXCLEQ))
            {
                return result = new ConditionalExpression(Expressions.ConditionalExpression.Operator.NotEquals, result, ConditionalExpression());
            }
            return result;
        }

        private Expression ConditionalExpression()
        {
            Expression result = Additive();
            while (true)
            {
                if (Match(TokenType.EQEQ))
                {
                    result = new ConditionalExpression(Expressions.ConditionalExpression.Operator.Equals, result, Additive());
                    continue;
                }
                if (Match(TokenType.EXCLEQ))
                {
                    result = new ConditionalExpression(Expressions.ConditionalExpression.Operator.NotEquals, result, Additive());
                    continue;
                }
                if (Match(TokenType.LT))
                {
                    result = new ConditionalExpression(Expressions.ConditionalExpression.Operator.LT, result, Additive());
                    continue;
                }
                if (Match(TokenType.LTEQ))
                {
                    result = new ConditionalExpression(Expressions.ConditionalExpression.Operator.LTEQ, result, Additive());
                    continue;
                }
                if (Match(TokenType.GT))
                {
                    result = new ConditionalExpression(Expressions.ConditionalExpression.Operator.GT, result, Additive());
                    continue;
                }
                if (Match(TokenType.GTEQ))
                {
                    result = new ConditionalExpression(Expressions.ConditionalExpression.Operator.GTEQ, result, Additive());
                    continue;
                }
                break;
            }
            return result;
        }

        private Expression Additive()
        {
            Expression result = Multiplicate();
            while (true)
            {
                if (Match(TokenType.Plus))
                {
                    result = new BinaryExpression('+', result, Multiplicate());
                    continue;
                }
                if (Match(TokenType.Minus))
                {
                    result = new BinaryExpression('-', result, Multiplicate());
                    continue;
                }
                break;
            }
            return result;
        }

        private Expression Multiplicate()
        {
            Expression result = Unary();
            while (true)
            {
                if (Match(TokenType.Star))
                {
                    result = new BinaryExpression('*', result, Unary());
                    continue;
                }
                if (Match(TokenType.Slash))
                {
                    result = new BinaryExpression('/', result, Unary());
                    continue;
                }
                break;
            }
            return result;
        }

        private Expression Unary()
        {
            if (Match(TokenType.Minus))
            {
                return new UnaryExpression('-', Primary());
            }
            return Primary();
        }
        
        private Expression Primary()
        {
            Token current = Get(0);

            if (Match(TokenType.Number))
            {
                return new ValueExpression(new DoubleValue(double.Parse(current.GetText())));
            }
            if (Match(TokenType.HEX))
            {
                return new ValueExpression(new DoubleValue(double.Parse(current.GetText())));
            }
            if (Match(TokenType.LParen))
            {
                Expression expression = Expression();
                Match(TokenType.RParen);
                return expression;
            }
            if (current.GetTokenType() == TokenType.Word && Get(1).GetTokenType() == TokenType.LParen)
            {
                return FunctionalExpression();
            }
            if (current.GetTokenType() == TokenType.Word && Get(1).GetTokenType() == TokenType.LBracket)
            {
                return Element();
            }
            if (Match(TokenType.Word) && current.GetTokenType() == TokenType.Point && Get(1).GetTokenType() == TokenType.Word)
            {
                string structureName = current.GetText();
                Consume(TokenType.Point);
                string valueName = Consume(TokenType.Word).GetText();
                return new StructureExpression(structureName, valueName);
            } 
            if (Match(TokenType.Word))
            {
                return new VariableExpression(current.GetText());
            }
            if (Match(TokenType.Text))
            {
                return new ValueExpression(new StringValue(current.GetText()));
            }
            if (Match(TokenType.Null))
            {
                return new ValueExpression(new StringValue(""));

            }
            throw new System.Exception("0c20000 " + pos + current.GetTokenType() + current.GetText());
        }

        private bool Match(TokenType type)
        {
            Token currrent = Get(0);
            if (type != currrent.GetTokenType()) return false;
            pos++;
            return true;
        }

        private Token Get(int relativePosition)
        {
            int position = pos + relativePosition;
            if (position >= size) return EOF;

            return tokens[position];
        }
        
        private Token Consume(TokenType type)
        {
            Token currrent = Get(0);
            if (type != currrent.GetTokenType())
            {
                throw new System.Exception($"0c18000 >> dont find {type} but {currrent.GetTokenType()}, position {tokens.IndexOf(currrent)}");
            }
            pos++;
            return currrent;
        }
    }
}