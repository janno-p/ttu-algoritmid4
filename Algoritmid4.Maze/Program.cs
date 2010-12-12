using System;

namespace Algoritmid4.Maze
{
    public static class Program
    {
        static void Main()
        {
            var maze = new Maze();
            if (!maze.ReadData(Console.In))
                return;

            maze.EliminateDeadEnds();

            var pathFinder = new PathFinder(maze);
            pathFinder.Find();

            maze.PrintData(Console.Out);
        }
    }
}
