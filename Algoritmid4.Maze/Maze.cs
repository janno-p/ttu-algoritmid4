using System;
using System.IO;

namespace Algoritmid4.Maze
{
    public class Maze
    {
        private int dimension;
        private Cell[] cells;
        private char[] outputData;

        public Cell SourceCell { get; private set; }
        public Cell TargetCell { get; private set; }

        public bool ReadData(TextReader reader)
        {
            try
            {
                dimension = Convert.ToInt32(reader.ReadLine());
            }
            catch (FormatException)
            {
                Console.WriteLine("Labürindi dimensiooni ei olnud võimalik lugeda.");
                return false;
            }

            var count = dimension * dimension;
            cells = new Cell[count];
            for (var i = 0; i < count; i++)
                cells[i] = new Cell();

            var width = 2 * dimension + 1;
            outputData = new char[width * width];
            for (var i = 0; i < width; i++)
            {
                for (var j = 0; j < width; j++)
                {
                    var c = (char)reader.Read();

                    outputData[i * width + j] = c;

                    // Esimene/viimane tulp/rida ja seinade ristumiskohad ei paku huvi
                    if (i == 0 || i == width - 1 || j == 0 || j == width - 1 || (i % 2 == 0 && j % 2 == 0))
                        continue;

                    var cell = cells[((i - 1) / 2) * dimension + ((j - 1) / 2)];

                    // Kui tegu on labürindi ruumiga, siis huvitavad ainult algus/lõpp ruumid
                    if (i % 2 == 1 && j % 2 == 1)
                    {
                        if (Char.ToUpper(c) == 'B')
                            SourceCell = cell;
                        if (Char.ToUpper(c) == 'F')
                            TargetCell = cell;
                        continue;
                    }

                    if (i % 2 == 0)
                    {
                        if (Char.ToUpper(c) == 'X')
                            continue;
                        cell.SetSouth(cells[(i / 2) * dimension + ((j - 1) / 2)]);
                    }
                    else
                    {
                        if (Char.ToUpper(c) == 'X')
                            continue;
                        cell.SetEast(cells[((i - 1) / 2) * dimension + (j / 2)]);
                    }
                }
                reader.ReadLine();
            }

            if (SourceCell == null)
            {
                Console.WriteLine("Andmetes puudub lähtepunkt");
                return false;
            }

            if (TargetCell == null)
            {
                Console.WriteLine("Andmetes puudub sihtpunkt");
                return false;
            }

            return true;
        }

        public void EliminateDeadEnds()
        {
            foreach (var cell in cells)
            {
                var current = cell;
                while (current != null)
                {
                    if (current == SourceCell || current == TargetCell || !current.IsDeadEnd)
                        break;
                    current.IsClosed = true;
                    current = current.GetNotClosedBound();
                }
            }
        }

        public void PrintData(TextWriter writer)
        {
            var width = 2 * dimension + 1;

            for (var i = 0; i < cells.Length; i++)
            {
                if (cells[i] == SourceCell || cells[i] == TargetCell)
                    continue;

                var x = 2 * (i / dimension) + 1;
                var y = 2 * (i % dimension) + 1;

                if (cells[i].IsInPath)
                {
                    outputData[x * width + y] = '*';
                    if (cells[i].South != null && cells[i].South.IsInPath) outputData[(x + 1) * width + y] = '*';
                    if (cells[i].North != null && cells[i].North.IsInPath) outputData[(x - 1) * width + y] = '*';
                    if (cells[i].East != null && cells[i].East.IsInPath) outputData[x * width + (y + 1)] = '*';
                    if (cells[i].West != null && cells[i].West.IsInPath) outputData[x * width + (y - 1)] = '*';
                    continue;
                }

                if (cells[i].IsVisited)
                {
                    outputData[x * width + y] = '.';
                    if (cells[i].South != null && cells[i].South.IsVisited) outputData[(x + 1) * width + y] = '.';
                    if (cells[i].East != null && cells[i].East.IsVisited) outputData[x * width + (y + 1)] = '.';
                    if (cells[i].North == SourceCell || cells[i].North == TargetCell) outputData[(x - 1) * width + y] = '.';
                    if (cells[i].West == SourceCell || cells[i].West == TargetCell) outputData[x * width + (y - 1)] = '.';
                    continue;
                }
            }

            for (var i = 0; i < width; i++)
                writer.WriteLine(outputData, i * width, width);
        }
    }
}