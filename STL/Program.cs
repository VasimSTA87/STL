using STL.Parser;
using STL.Statements;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace STL
{
    internal class Program
    {
         static void Main(string[] args)
         {
            //Form editor = new Editor.Editor();
            //Application.EnableVisualStyles();
            //Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new Editor.Editor());


            //Console.WriteLine(1);
            string input = File.ReadAllText("C:\\Users\\User\\source\\repos\\stl\\STL\\test.txt");
            List<Token> tokens = new Lexer(input).Tokenize();
            
            for (int i = 0; i < tokens.Count; i++)
            {
                System.Console.WriteLine(tokens[i].GetTokenType() + " " + tokens[i].GetText());
            }

            Parser.Parser parser = new Parser.Parser(tokens);
            Statement program = parser.Parse();
            program.Execute();
            
        }
    }
}