using STL.Parser;
using STL.Statements;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.IO;

namespace STL.Editor
{
    public partial class Editor : Form
    {
        private bool showTokens = false;

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool AllocConsole();

        private static Process consoleProcess;


        public Editor()
        {
            InitializeComponent();
        }

        private void RunFile(object sender, EventArgs e)
        {
            STLIO.Console.Print(0);
            string text = textBox.Text;
            List<Token> tokens = new Lexer(text).Tokenize();

            if (showTokens)
            {
                for (int i = 0; i < tokens.Count; i++)
                {
                    Console.WriteLine(tokens[i].GetTokenType() + " " + tokens[i].GetText());
                }
            }
            

            Parser.Parser parser = new Parser.Parser(tokens);
            Statement program = parser.Parse();
            program.Execute();
        }

        private void showTokenListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            showTokens = !showTokens;
        }

        private void OpenConsole()
        {
            ProcessStartInfo psi = new ProcessStartInfo()
            {
                FileName = "cmd.exe",
                UseShellExecute = false,
                RedirectStandardInput = true,
                CreateNoWindow = false 
            };

            consoleProcess = Process.Start(psi);
        }
        public static void Print(object o)
        {
            //consoleProcess.StandardInput.Write($"echo {o.ToString()}");
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
