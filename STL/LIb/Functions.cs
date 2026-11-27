using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Remoting.Messaging;

namespace STL.LIb
{
    internal class Functions
    {
        private static Dictionary<string, Function> functions = new Dictionary<string, Function>()
        {
            {"sin", new SinFunction()},
            {"cos", new CosFunction()},
            {"tan", new TanFunction()},
            {"newArray", new ArrayFunction()},
            {"len", new Length()},
            {"stringToArray", new StringToArray()},
            {"readf", new ReadFile()},
            {"writef", new WriteFile()},
            {"move", new Move()},
            {"copy", new Copy()},
            {"del", new Delete()},
            {"existsFile", new Exists()},
            {"appendText", new AppendText()},
            {"input", new InputConsole()},
            {"toNum", new ParseNum()},
            
            {"addToArr", new AddToArray()},

        };

        public static bool IsExists(string name)
        {
            return functions.ContainsKey(name);
            
        }

        public static Function Get(string name)
        {
            if (!IsExists(name)) throw new Exception("0c80000 >> variable dont exists");
            return functions[name];
        }

        public static void Set(string name, Function function)
        {
            if (IsExists(name))
            {
               functions[name] = function;
                return;
            }
            functions.Add(name, function);
        }
    }

    class SinFunction : Function
    {
        public Value Execute(Value[] args)
        {
            if (args.Length != 1) throw new Exception("0c13000 >> one args expected");
            return new DoubleValue(Math.Sin(args[0].ToDouble()));
        }
    }

    class CosFunction : Function
    {
        public Value Execute(Value[] args)
        {
            if (args.Length != 1) throw new Exception("0c13000 >> one args expected");
            return new DoubleValue(Math.Cos(args[0].ToDouble()));
        }
    }

    class TanFunction : Function
    {
        public Value Execute(Value[] args)
        {
            if (args.Length != 1) throw new Exception("0c13000 >> one args expected");
            return new DoubleValue(Math.Tan(args[0].ToDouble()));
        }
    }

    class ArrayFunction : Function
    {
        public Value Execute(Value[] args)
        {
            if (args.Length == 1)
                return new ArrayValue(args[0].ToInt());
            
            return new ArrayValue(args);
        }
    }

    class Length : Function
    {
        public Value Execute(Value[] args)
        {
            if (args.Length == 1)
            {
                return new DoubleValue(args[0].ToString().Length);
            }
            else
            {
                return new DoubleValue(args.Length);
            }
        }
    }

    class StringToArray : Function
    {
        public Value Execute(Value[] args)
        {
           // string a = args[0].ToString();
            return new ArrayValue(args[0].ToString());
        }
    }

    class ReadFile : Function
    {
        public Value Execute(Value[] args)
        {
            return new StringValue(File.ReadAllText(args[0].ToString()));
        }
    }

    class WriteFile : Function
    {
        public Value Execute(Value[] args)
        {
            File.Create(args[0].ToString());
            return null;
        }
    }

    class Delete : Function
    {
        public Value Execute(Value[] args)
        {
            File.Delete(args[0].ToString());
            return null;
        }
    }

    class Exists : Function
    {
        public Value Execute(Value[] args)
        {
            return new DoubleValue(File.Exists(args[0].ToString()));
        }
    }

    class AppendText : Function
    {
        public Value Execute(Value[] args)
        {
            File.AppendAllText(args[0].ToString(), args[1].ToString());
            return null;
        }
    }

    class Copy : Function
    {
        public Value Execute(Value[] args)
        {
            File.Copy(args[0].ToString(), args[1].ToString());
            return null;
        }
    }

    class Move : Function
    {
        public Value Execute(Value[] args)
        {
            File.Move(args[0].ToString(), args[1].ToString());
            return null;
        }
    }

    class InputConsole : Function
    {
        public Value Execute(Value[] args)
        {
            return new StringValue(Console.In.ReadLine());
        }
    }

    class ParseNum : Function
    {
        public Value Execute(Value[] args)
        {
            return new DoubleValue(args[0].ToDouble());
        }
    }

    class AddToArray : Function
    {
        public Value Execute(Value[] args)
        {
            return new DoubleValue(args[0].ToDouble());
        }
    }
}
