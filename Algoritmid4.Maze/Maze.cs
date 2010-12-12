using System;
using System.IO;

namespace Algoritmid4.Maze
{
    public class Maze
    {
        private int dimension;
        private Cell[] cells;

        public Cell SourceCell { get; private set; }
        public Cell TargetCell { get; private set; }

        public void ReadData(TextReader reader)
        {
            dimension = Convert.ToInt32(reader.ReadLine());

            var count = dimension * dimension;
            cells = new Cell[count];
            for (var i = 0; i < count; i++)
                cells[i] = new Cell();

            var width = 2 * dimension + 1;
            for (var i = 0; i < width; i++)
            {
                for (var j = 0; j < width; j++)
                {
                    var c = (char)reader.Read();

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
            /*
             * for (int i = 0; i < 2 * m_dimension + 1; i++)
		out << "X";
	out << endl;

	for (int i = 0; i < m_dimension; i++)
	{
		out << "X";
		for (int j = 0; j < m_dimension; j++)
		{
			Cell* cell = m_cells[i * m_dimension + j];

			if (cell == m_beginCell) out << "B";
			else if (cell == m_endCell) out << "F";
			else if (cell->IsClosed()) out << "=";
			else out << " ";

			Cell* east = cell->GetEast();
			if (east == 0) out << "X";
			else if (east->IsClosed() || cell->IsClosed()) out << "=";
			else out << " ";
		}
		out << endl << "X";
		for (int j = 0; j < m_dimension; j++)
		{
			Cell* cell = m_cells[i * m_dimension + j];

			Cell* south = cell->GetSouth();
			if (south == 0) out << "X";
			else if (south->IsClosed() || cell->IsClosed()) out << "=";
			else out << " ";

			out << "X";
		}
		out << endl;
	}*/
        }
    }
}