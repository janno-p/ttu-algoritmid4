namespace Algoritmid4.Maze
{
    /// <summary>
    /// Iseloomustab ühte labürindi ruumi.
    /// </summary>
    public class Cell
    {
        // Defineerimine naaberlahtrite indeksite konstandid
        private const int NorthBound = 0;
        private const int SouthBound = 1;
        private const int EastBound = 2;
        private const int WestBound = 3;

        // Antud lahtri naaberlahtrid
        private readonly Cell[] boundedCells = new Cell[4];

        /// <summary>
        /// Näitab, kas antud lahter on sulgetud, mis tähendab, et lahtrit
        /// ei arvestata raja otsimisel (tupik).
        /// </summary>
        public bool IsClosed { get; set; }

        /// <summary>
        /// Näitab, kas raja otsimise algoritm on seda lahtrit läbinud.
        /// </summary>
        public bool IsVisited { get; set; }

        /// <summary>
        /// Näitab, kas antud lahter kuulub leitud raja koosseisu.
        /// </summary>
        public bool IsInPath { get; set; }

        /// <summary>
        /// Annab juurdepääsu antud lahtri naaberlahtritele.
        /// </summary>
        public Cell[] BoundedCells { get { return boundedCells; } }

        /// <summary>
        /// Tagastab antud lahtri ülemise naabri.
        /// </summary>
        public Cell North { get { return BoundedCells[NorthBound]; } }

        /// <summary>
        /// Tagastab antud lahtri alumise naabri.
        /// </summary>
        public Cell South { get { return BoundedCells[SouthBound]; } }

        /// <summary>
        /// Tagastab antud lahtri parempoolse naabri.
        /// </summary>
        public Cell East { get { return BoundedCells[EastBound]; } }

        /// <summary>
        /// Tagastab antud lahtri vasakpoolse naabri.
        /// </summary>
        public Cell West { get { return BoundedCells[WestBound]; } }

        /// <summary>
        /// Näitab, kas antud lahter on tupik. Tupikuks loetakse lahtrit,
        /// millel on maksimaalselt 1 naaber, mis ei ole omakorda tupik.
        /// </summary>
        public bool IsDeadEnd
        {
            get
            {
                // Tupikuks nimetatud lahter on nagunii tupik
                if (IsClosed)
                    return true;

                // Loeme üle naabrid, kes ei ole ise tupikud
                var count = 0;
                foreach (var cell in boundedCells)
                    if (cell != null && !cell.IsClosed)
                        count++;

                return count < 2;
            }
        }

        /// <summary>
        /// Tagastab selle naabri tupikuks kuulutatud lahtril, kes ise ei ole tupik.
        /// </summary>
        /// <returns>Leitud lahter.</returns>
        public Cell GetNotClosedBound()
        {
            foreach (var cell in boundedCells)
                if (cell != null && !cell.IsClosed)
                    return cell;
            return null;
        }

        /// <summary>
        /// Loob kahepoolse seose antud lahtri ja tema allpoolse naabri vahel.
        /// </summary>
        /// <param name="cell">Naaberlahter, mille seost luuakse.</param>
        public void SetSouth(Cell cell)
        {
            boundedCells[SouthBound] = cell;
            if (cell != null)
                cell.boundedCells[NorthBound] = this;
        }

        /// <summary>
        /// Loob kahepoolse seose antud lahtri ja tema parempoolse naabri vahel.
        /// </summary>
        /// <param name="cell">Naaberlahter, mille seost luuakse.</param>
        public void SetEast(Cell cell)
        {
            boundedCells[EastBound] = cell;
            if (cell != null)
                cell.boundedCells[WestBound] = this;
        }
    }
}