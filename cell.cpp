/**
 * @file    cell.cpp
 * @version 0.1
 */

#include "cell.hpp"

Cell::Cell()
	: m_north(0), m_south(0), m_east(0), m_west(0), m_closed(false)
{}

bool Cell::IsDeadEnd() const
{
	if (m_closed) return true;

	int count = 0;
	if (m_north != 0 && !m_north->m_closed) count++;
	if (m_south != 0 && !m_south->m_closed) count++;
	if (m_east != 0 && !m_east->m_closed) count++;
	if (m_west != 0 && !m_west->m_closed) count++;
	return count < 2;
}

Cell* Cell::Close()
{
	m_closed = true;
	if (m_north != 0 && !m_north->m_closed) return m_north;
	if (m_south != 0 && !m_south->m_closed) return m_south;
	if (m_east != 0 && !m_east->m_closed) return m_east;
	if (m_west != 0 && !m_west->m_closed) return m_west;
	return 0;
}

void Cell::SetSouth(Cell* cell)
{
	m_south = cell;
	if (m_south != 0) m_south->m_north = this;
}

void Cell::SetEast(Cell* cell)
{
	m_east = cell;
	if (m_east != 0) m_east->m_west = this;
}
