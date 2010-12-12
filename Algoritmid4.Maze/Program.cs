using System;
using System.IO;

namespace Algoritmid4.Maze
{
    /// <summary>
    /// Programmi põhiobjekt
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// Programmi põhimeetod, mis käivitab labürindi lahendamise algoritmi.
        /// </summary>
        /// <param name="args">Programmile kasutaja poolt antud käsurea parameetrid.</param>
        static void Main(string[] args)
        {
            // Üritame avada sisendit
            var reader = OpenReader(args);
            if (reader == null)
                return;

            // Üritame avada väljundit
            var writer = OpenWriter(args);
            if (writer == null)
                return;

            // Loome uue labürindi objekti ja loeme sisendist selle struktuuri
            var maze = new Maze();
            if (!maze.ReadData(reader))
                return;

            // Eemaldame harud, mis lõpevad tupikuga
            maze.EliminateDeadEnds();

            // Otsib parima raja järelejäänud lahtrite hulgast
            var pathFinder = new PathFinder(maze);
            pathFinder.Find();

            // Kuvame lahenduse väljundis
            maze.PrintData(writer);
        }

        /// <summary>
        /// Kui kasutaja on määranud sisendfaili nime, siis üritatakse seda avada.
        /// Vastasel juhul loetakse sisend konsoolilt.
        /// </summary>
        /// <param name="args">Programmile antud käsurea parameetrid.</param>
        /// <returns>Valitud sisend.</returns>
        private static TextReader OpenReader(string[] args)
        {
            if (args.Length < 1)
                return Console.In;

            try
            {
                return new StreamReader(File.OpenRead(args[0]));
            }
            catch (Exception e)
            {
                Console.WriteLine("Ei saanud avada faili {0}: {1}", args[0], e.Message);
                return null;
            }
        }

        /// <summary>
        /// Kui kasutaja on määranud väljundfaili nime, siis üritatakse seda avada.
        /// Vastasel juhul kuvatakse väljund konsoolile.
        /// </summary>
        /// <param name="args">Programmile antud käsurea parameetrid.</param>
        /// <returns>Valitud väljund.</returns>
        private static TextWriter OpenWriter(string[] args)
        {
            // Väljundfaili nimi käsureal teisena
            if (args.Length < 2)
                return Console.Out;

            try
            {
                return new StreamWriter(File.OpenWrite(args[1]));
            }
            catch (Exception e)
            {
                Console.WriteLine("Ei saanud avada faili {0}: {1}", args[1], e.Message);
                return null;
            }
        }
    }
}
