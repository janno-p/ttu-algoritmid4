using System;
using System.IO;

namespace Algoritmid4.Maze
{
    /// <summary>
    /// Iseloomustab labürindi struktuuri.
    /// </summary>
    public class Maze
    {
        private int dimension;
        private Cell[] cells;
        private char[] outputData;

        /// <summary>
        /// Labürindi lähtepunkt.
        /// </summary>
        public Cell SourceCell { get; private set; }

        /// <summary>
        /// Labürindi sihtpunkt.
        /// </summary>
        public Cell TargetCell { get; private set; }

        /// <summary>
        /// Loeb sisendist labürindi struktuuri.
        /// </summary>
        /// <param name="reader">Sisend, kust lugeda.</param>
        /// <returns>True, kui ühtegi viga ei tekkinud.</returns>
        public bool ReadData(TextReader reader)
        {
            // Labürindi suuruse lugemine esimeselt realt
            try
            {
                dimension = Convert.ToInt32(reader.ReadLine());
            }
            catch (FormatException)
            {
                Console.WriteLine("Labürindi dimensiooni ei olnud võimalik lugeda.");
                return false;
            }

            // Algväärtustame labürindi kõik lahtrid
            Build();

            // Ehitame labürindi struktuuri
            ReadStructure(reader);

            // Peab olema antud lähtepunkt
            if (SourceCell == null)
            {
                Console.WriteLine("Andmetes puudub lähtepunkt");
                return false;
            }

            // Peab olema antud sihtpunkt
            if (TargetCell == null)
            {
                Console.WriteLine("Andmetes puudub sihtpunkt");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Algväärtustab terve labürindi lahtrite näol.
        /// </summary>
        private void Build()
        {
            cells = new Cell[dimension * dimension];
            for (var i = 0; i < cells.Length; i++)
                cells[i] = new Cell();
        }

        /// <summary>
        /// Loeme sisse sisendist labürindi struktuuri.
        /// </summary>
        /// <param name="reader">Sisend.</param>
        private void ReadStructure(TextReader reader)
        {
            // Algväärtustame labürindi struktuuri tabeli
            var width = 2 * dimension + 1;
            outputData = new char[width * width];

            // Loeme andmed sisse rida haaval
            for (var i = 0; i < width; i++)
            {
                for (var j = 0; j < width; j++)
                    BuildElement((char)reader.Read(), i, j, width);
                reader.ReadLine();
            }
        }

        /// <summary>
        /// Väärtustab sisseloetud sümboli alusel labürindi strutuuri andmeid.
        /// </summary>
        /// <param name="c">Struktuuri kirjeldav sümbol.</param>
        /// <param name="i">Tabeli rea indeks.</param>
        /// <param name="j">Tabeli veeru indeks.</param>
        /// <param name="width">Tabeli laius.</param>
        private void BuildElement(char c, int i, int j, int width)
        {
            // Salvestame sümboli tabelisse
            outputData[i * width + j] = c;

            // Esimene/viimane tulp/rida ja seinade ristumiskohad ei paku huvi
            if (i == 0 || i == width - 1 || j == 0 || j == width - 1 || (i % 2 == 0 && j % 2 == 0))
                return;

            // Sümbolile vastav lahter
            var cell = cells[((i - 1) / 2) * dimension + ((j - 1) / 2)];

            // Kui tegu on labürindi ruumiga, siis huvitavad ainult algus/lõpp ruumid
            if (i % 2 == 1 && j % 2 == 1)
            {
                if (Char.ToUpper(c) == 'B')
                    SourceCell = cell;
                if (Char.ToUpper(c) == 'F')
                    TargetCell = cell;
                return;
            }

            if (i % 2 == 0)
            {
                // Horisontaalsed seinad
                if (Char.ToUpper(c) == 'X')
                    return;
                cell.SetSouth(cells[(i / 2) * dimension + ((j - 1) / 2)]);
            }
            else
            {
                // Vertikaalsed seinad
                if (Char.ToUpper(c) == 'X')
                    return;
                cell.SetEast(cells[((i - 1) / 2) * dimension + (j / 2)]);
            }
        }

        /// <summary>
        /// Eemaldame kõik tupikud.
        /// </summary>
        public void EliminateDeadEnds()
        {
            // Vaatame üle kõik lahtrid
            foreach (var cell in cells)
            {
                var current = cell;
                while (current != null)
                {
                    // Kui tegu on lähte/sihtpunktiga või mitte tupikuga siis pole vaja vaadata
                    if (current == SourceCell || current == TargetCell || !current.IsDeadEnd)
                        break;

                    // Sulge antud lahter
                    current.IsClosed = true;

                    // Leia temast järgmine lahter, et kontrollida, ega see ei ole muutunud omakorda tupikuks
                    current = current.GetNotClosedBound();
                }
            }
        }

        /// <summary>
        /// Kirjutab väljundise labürindi lahenduse.
        /// </summary>
        /// <param name="writer">Väljund, kuhu kirjutada.</param>
        public void PrintData(TextWriter writer)
        {
            // Väljundi tabeli laius
            var width = 2 * dimension + 1;

            // Salvestame info raja läbimise kohta tabelis
            for (var i = 0; i < cells.Length; i++)
            {
                // Lähte ja sihtpunkt jäävad originaalkujule
                if (cells[i] == SourceCell || cells[i] == TargetCell)
                    continue;

                // Teisendame lahtri koordinaadi tabeli koordinaadiks
                var x = 2 * (i / dimension) + 1;
                var y = 2 * (i % dimension) + 1;

                // Kirjuta raja läbimise info
                if (PrintPath(cells[i], x, y, width))
                    continue;

                // Kirjuta külastatud lahtrite info
                PrintVisitedTrails(cells[i], x, y, width);
            }

            // Tabeli reaalne kirjutamine väljundisse rida haaval
            for (var i = 0; i < width; i++)
                writer.WriteLine(outputData, i * width, width);
        }

        /// <summary>
        /// Tähistab väljundi tabelis lahtrid, mille raja otsimise algoritm rajaks valis
        /// tärniga "*".
        /// </summary>
        /// <param name="cell">Konkreetne lahter, mille jaoks rada märkida.</param>
        /// <param name="x">Lahtri rida väljundi tabelis.</param>
        /// <param name="y">Lahtri tulp väljundi tabelis.</param>
        /// <param name="width">Väljundi tabeli laius.</param>
        private bool PrintPath(Cell cell, int x, int y, int width)
        {
            if (!cell.IsInPath)
                return false;

            outputData[x * width + y] = '*';
            if (cell.South != null && cell.South.IsInPath)
                outputData[(x + 1) * width + y] = '*';
            if (cell.North != null && cell.North.IsInPath)
                outputData[(x - 1) * width + y] = '*';
            if (cell.East != null && cell.East.IsInPath)
                outputData[x * width + (y + 1)] = '*';
            if (cell.West != null && cell.West.IsInPath)
                outputData[x * width + (y - 1)] = '*';

            return true;
        }

        /// <summary>
        /// Tähistab väljundi tabelis lahtrid, mida raja otsimise algoritm oma
        /// teel läbis punktiga ".".
        /// </summary>
        /// <param name="cell">Konkreetne lahter, mille jaoks rada märkida.</param>
        /// <param name="x">Lahtri rida väljundi tabelis.</param>
        /// <param name="y">Lahtri tulp väljundi tabelis.</param>
        /// <param name="width">Väljundi tabeli laius.</param>
        private void PrintVisitedTrails(Cell cell, int x, int y, int width)
        {
            if (!cell.IsVisited)
                return;

            outputData[x * width + y] = '.';
            if (cell.South != null && cell.South.IsVisited)
                outputData[(x + 1) * width + y] = '.';
            if (cell.East != null && cell.East.IsVisited)
                outputData[x * width + (y + 1)] = '.';
            if (cell.North == SourceCell || cell.North == TargetCell)
                outputData[(x - 1) * width + y] = '.';
            if (cell.West == SourceCell || cell.West == TargetCell)
                outputData[x * width + (y - 1)] = '.';
        }
    }
}