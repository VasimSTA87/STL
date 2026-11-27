using System.Collections.Generic;
using System;

namespace STL.LIb
{
    internal class Variables
    {
        private static Dictionary<string, Value> variables = new Dictionary<string, Value>()
        {
            { "pi", new DoubleValue(Math.PI) },
            { "e", new DoubleValue(Math.E) },
            { "zero", new DoubleValue(148)}
            
        };

        private static Stack<Dictionary<string, Value>> stack = new Stack<Dictionary<string, Value>>();

        public static void Push()
        {
            stack.Push(new Dictionary<string, Value>(variables));
        }

        public static void Pop()
        {
            variables = stack.Pop();
        }

        public static bool IsExists(string name) 
        { 
            return variables.ContainsKey(name);
        }

        public static Value Get(string name) 
        {
            if (!IsExists(name)) throw new Exception("0c80000 >> variable dont exists " + name);
            return variables[name]; 
        }

        public static void Set(string name, Value value) 
        {
            if (IsExists(name))
            {
                variables[name] = value;
                return;
            }
            variables.Add(name, value); 
        }

    }
}
