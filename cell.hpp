/**
 * @file    cell.hpp
 * @version 0.1
 */

#ifndef CELL_H_
#define CELL_H_

/**
 * Iseloomustab ühte lahtrit labürindis. Iga lahter on teadlik enda naabritest
 * ja millises suunas need asuvad.
 */
class Cell
{
public:
	explicit Cell();

	inline bool IsClosed() const { return m_closed; }
	bool IsDeadEnd() const;
	Cell* Close();

	void SetSouth(Cell* cell);
	void SetEast(Cell* cell);

	inline Cell* GetSouth() const { return m_south; }
	inline Cell* GetEast() const { return m_east; }

private:
	bool m_closed;
	Cell* m_north;
	Cell* m_south;
	Cell* m_east;
	Cell* m_west;
};

#endif
