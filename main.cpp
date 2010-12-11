/*
 * main.cpp
 *
 *  Created on: Dec 11, 2010
 *      Author: janno
 */

#include <iostream>
#include <string>

#include "maze.hpp"

using namespace std;

int main()
{
	Maze maze;
	maze.ReadData(cin);
	maze.EliminateDeadEnds();
	maze.Print(cout);
	return 0;
}
