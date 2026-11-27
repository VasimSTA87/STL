using System.Collections.Generic;

namespace STL.Statements
{
    internal class BlockStatement : Statement
    {
        private List<Statement> statements;

        public BlockStatement()
        {
            statements = new List<Statement>();
        }

        public void Add(Statement statement)
        {
            statements.Add(statement);
        }

        public void Execute()
        {
            foreach (var item in statements)
            {
                item.Execute();
            }
        }
    }
}
