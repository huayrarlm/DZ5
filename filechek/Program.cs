using System;
using System.IO;

namespace filechek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(File.Exists($"{Directory.GetCurrentDirectory()}\\..\\..\\..\\text.txt"));
        }
    }
}
