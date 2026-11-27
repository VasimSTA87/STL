using System;
using System.IO;
using System.Reflection;

namespace STL.Statements
{
    internal class ImportStatement : Statement
    {
        private readonly string typeOfFile;
        private readonly string directory;

        public ImportStatement(string type, string dir)
        {
            directory = dir;
            typeOfFile = type;
        }

        public void Execute()
        {
            string p = AppDomain.CurrentDomain.BaseDirectory;
            string path = p + "ExternalLibrary\\" + directory + "." + typeOfFile;
            Console.WriteLine(path);
            if (typeOfFile == "cs")
            {
                Assembly assembly = Assembly.LoadFrom(path);

                Type type = assembly.GetType("STD.STD");
                MethodInfo method = type.GetMethod("HI");
                method.Invoke(null, null);
            }
        }
    }
}
