/*
 * maze.hpp
 *
 *  Created on: Dec 11, 2010
 *      Author: janno
 */

#ifndef MAZE_HPP_
#define MAZE_HPP_

#include <istream>

#include "cell.hpp"

class Maze
{
public:
	explicit Maze();
	~Maze();

	void ReadData(std::istream& in);
	void EliminateDeadEnds();

	void Print(std::ostream& out);

private:
	int m_dimension;
	Cell** m_cells;
	Cell* m_beginCell;
	Cell* m_endCell;
};

#endif /* MAZE_HPP_ */
