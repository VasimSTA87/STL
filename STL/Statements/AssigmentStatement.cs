using STL.Expressions;
using STL.LIb;

namespace STL.Statements
{
    internal class AssigmentStatement : Statement
    {
        private readonly string variable;
        private readonly Expression expression;

        public AssigmentStatement(string variable, Expression expression)
        {
            this.variable = variable;
            this.expression = expression;
        }

        public void Execute()
        {
            Value result = expression.Eval();
            Variables.Set(variable, result);
        }
    }
}
