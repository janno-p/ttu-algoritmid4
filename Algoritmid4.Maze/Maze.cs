namespace Algoritmid4.Maze
{
    public class Maze
    {
        private readonly Cell[,] cells;

        public Cell this[int row, int column]
        {
            get { return cells[row, column]; }
        }

        public Maze(int dimension)
        {
            cells = new Cell[dimension, dimension];
            for (var i = 0; i < cells.Length; i++)
                cells[i / dimension, i % dimension] = new Cell();
        }
    }
}