using STL.LIb;
using System.Collections.Generic;

namespace STL.Statements
{
    internal class FunctionDefineStatement : Statement
    {
        private readonly string name;
        private readonly List<string> argNames;
        private readonly Statement body;

        public FunctionDefineStatement(string name, List<string> argNames, Statement body)
        {
            this.name = name;
            this.argNames = argNames;
            this.body = body;
        }

        public void Execute()
        {
            Functions.Set(name, new UserDefineFunction(argNames, body));
        }
    }
}
