using System;

namespace Algoritmid4.Maze
{
    public static class Program
    {
        static void Main()
        {
            var maze = new Maze();
            maze.ReadData(Console.In);
            maze.EliminateDeadEnds();

            var l = new List<int>();
            l.Add(1);
            l.Add(2);
            l.Add(3);

            Console.WriteLine(l.Find(3));

            var s1 = "tere";
            var s2 = "vana";
            var s3 = "kere";

            var l2 = new List<string>();
            l2.Add(s1);
            l2.Add(s2);
            l2.Add(s3);

            Console.WriteLine(l2.Find("kere"));
        }
    }
}
