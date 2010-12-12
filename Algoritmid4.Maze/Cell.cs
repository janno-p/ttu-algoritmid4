namespace Algoritmid4.Maze
{
    public class Cell
    {
        private const int NorthBound = 0;
        private const int SouthBound = 1;
        private const int EastBound = 2;
        private const int WestBound = 3;

        private readonly Cell[] boundedCells = new Cell[4];

        public bool IsClosed { get; set; }
        public bool IsVisited { get; set; }
        public bool IsInPath { get; set; }
        public Cell[] BoundedCells { get { return boundedCells; } }

        public Cell North { get { return BoundedCells[NorthBound]; } }
        public Cell South { get { return BoundedCells[SouthBound]; } }
        public Cell East { get { return BoundedCells[EastBound]; } }
        public Cell West { get { return BoundedCells[WestBound]; } }

        public bool IsDeadEnd
        {
            get
            {
                if (IsClosed)
                    return true;

                var count = 0;
                foreach (var cell in boundedCells)
                    if (cell != null && !cell.IsClosed)
                        count++;

                return count < 2;
            }
        }

        public Cell GetNotClosedBound()
        {
            foreach (var cell in boundedCells)
                if (cell != null && !cell.IsClosed)
                    return cell;
            return null;
        }

        public void SetSouth(Cell cell)
        {
            boundedCells[SouthBound] = cell;
            if (cell != null)
                cell.boundedCells[NorthBound] = this;
        }

        public void SetEast(Cell cell)
        {
            boundedCells[EastBound] = cell;
            if (cell != null)
                cell.boundedCells[WestBound] = this;
        }
    }
}