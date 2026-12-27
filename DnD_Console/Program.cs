using System.Text;
using DnD_Combat.Core;

namespace DnD_Combat.ConsoleApp
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.Title = "D&D Combat";

            //Console.ForegroundColor = ConsoleColor.Yellow;
            //Console.BackgroundColor = ConsoleColor.Blue;
            //Console.SetWindowSize(30, 15);
            //Console.SetBufferSize(30, 15);
            Console.Clear();
            //Random rnd = new();

            Console.WriteLine(Dice.Roll(20));
        }
    }
}