using System;
using System.Collections.Generic;
using System.Text;

namespace Algoritmid4.Maze
{
    class Program
    {
        static void Main(string[] args)
        {
            var maze = new Maze(200);
            if (maze[0, 0] == null)
                Console.WriteLine("tere");
        }
    }
}
