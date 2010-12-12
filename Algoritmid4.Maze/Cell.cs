namespace Algoritmid4.Maze
{
    public class Cell
    {
        public const int NorthBound = 0;
        public const int SouthBound = 1;
        public const int EastBound = 2;
        public const int WestBound = 3;

        private readonly Cell[] boundedCells = new Cell[4];

        public bool IsClosed { get; set; }
        public Cell[] BoundedCells { get { return boundedCells; } }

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