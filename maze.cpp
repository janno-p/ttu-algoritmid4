/*
 * maze.cpp
 *
 *  Created on: Dec 11, 2010
 *      Author: janno
 */

#include <cctype>
#include <istream>
#include <limits>

#include "maze.hpp"

using namespace std;

Maze::Maze() : m_dimension(0), m_cells(0), m_beginCell(0), m_endCell(0)
{}

Maze::~Maze()
{
	int count = m_dimension * m_dimension;
	for (int i = 0; i < count; i++) delete m_cells[i];
	delete [] m_cells;
}

void Maze::ReadData(istream& in)
{
	in >> m_dimension;
	in.ignore(numeric_limits<streamsize>::max(), '\n');

	int count = m_dimension * m_dimension;
	m_cells = new Cell*[count];
	for (int i = 0; i < count; i++) m_cells[i] = new Cell;

	int width = 2 * m_dimension + 1;
	for (int i = 0; i < width; i++)
	{
		for (int j = 0; j < width; j++)
		{
			char c = in.get();

			// Esimene/viimane tulp/rida ei paku huvi
			if (i == 0 || i == width - 1 || j == 0 || j == width - 1) continue;
			// Samuti ei oma erilist infot seinade ristumiskohad
			if (i % 2 == 0 && j % 2 == 0) continue;

			Cell* currentCell = m_cells[((i - 1) / 2) * m_dimension + ((j - 1) / 2)];

			// Kui tegu on labürindi ruumiga, siis huvitavad ainult algus/lõpp ruumid
			if (i % 2 == 1 && j % 2 == 1)
			{
				if (toupper(c) == 'B') m_beginCell = currentCell;
				if (toupper(c) == 'F') m_endCell = currentCell;
				continue;
			}

			if (i % 2 == 0)
			{
				if (toupper(c) == 'X') continue;
				currentCell->SetSouth(m_cells[(i / 2) * m_dimension + ((j - 1) / 2)]);
			}
			else
			{
				if (toupper(c) == 'X') continue;
				currentCell->SetEast(m_cells[((i - 1) / 2) * m_dimension + (j / 2)]);
			}
		}

		in.ignore(numeric_limits<streamsize>::max(), '\n');
	}
}

void Maze::Print(ostream& out)
{
	for (int i = 0; i < 2 * m_dimension + 1; i++)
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
	}
}

void Maze::EliminateDeadEnds()
{
	int count = m_dimension * m_dimension;
	for (int i = 0; i < count; i++)
	{
		Cell* current = m_cells[i];
		while (current)
		{
			if (current == m_beginCell || current == m_endCell || !current->IsDeadEnd())
				break;
			current = current->Close();
		}
	}
}
