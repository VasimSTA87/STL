using STL.Expressions;
using STL.LIb;
using System.Collections.Generic;

namespace STL.Statements
{
    internal class StructAssigmentStatement : Statement
    {
        private readonly string structName;
        private Dictionary<string, Value> values = new Dictionary<string, Value>();

        public StructAssigmentStatement(string structName, List<string> names, Dictionary<string, Expression> valueses)
        {
            this.structName = structName;
            for (int i = 0; i < valueses.Count; i++)
            {
                values.Add(names[i], valueses[names[i]].Eval());
            }
        }

        public void Execute()
        {
            Structures.SetStructure(structName, values);
        }
    }
}
