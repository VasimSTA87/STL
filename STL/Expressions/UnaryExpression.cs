using STL.LIb;

namespace STL.Expressions
{
    internal class UnaryExpression : Expression
    {
        private readonly char operation;
        private readonly Expression operand;

        public UnaryExpression(char operation, Expression operand)
        {
            this.operation = operation;
            this.operand = operand;
        }

        public Value Eval()
        {
            if (operation == '-')
            {
                return new DoubleValue(-operand.Eval().ToDouble());
            }
            return operand.Eval();
        }
    }
}
