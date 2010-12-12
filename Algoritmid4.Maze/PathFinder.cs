namespace Algoritmid4.Maze
{
    /// <summary>
    /// Objekt, mis otsib labürindi ruutude hulgast kõige optimaalsema tee
    /// lähtepunktist sihtpunkti. Selle jaoks kasutatakse graafi laiuti läbimist
    /// (BFS).
    /// </summary>
    public class PathFinder
    {
        /// <summary>
        /// Üks rajaelement, mis iseloomustab otsingu konkreetset sügavust.
        /// Lisaks viitab ta teistele sama taseme elementidele ning teab,
        /// millist lahtrile labürindis ta vastab.
        /// </summary>
        private class PathNode
        {
            /// <summary>
            /// Konkreetne labürindi lahter.
            /// </summary>
            public Cell Cell { get; set; }

            /// <summary>
            /// Viide sellele rajaelemendile, millest siia jõuti.
            /// </summary>
            public PathNode BeginningNode { get; set; }

            /// <summary>
            /// Teised sama taseme rajaelemendid.
            /// </summary>
            public PathNode NextSiblingNode { get; set; }
        }

        private readonly Maze maze;
        private readonly Stack<PathNode> path = new Stack<PathNode>();

        /// <summary>
        /// Algväärtustab uue rajaleidja objekti.
        /// </summary>
        /// <param name="maze">Labürint, mille lahendust otsitakse.</param>
        public PathFinder(Maze maze)
        {
            this.maze = maze;
        }

        /// <summary>
        /// Käivitab raja otsimise algoritmi.
        /// Esimeseks elemendiks määratakse labürindi lähtelahter.
        /// </summary>
        public void Find()
        {
            // Märgime kohe antud lahtri külastatuks
            maze.SourceCell.IsVisited = true;

            // Esimese lahtri jaoks vastav rajaelement
            var sourceNode = new PathNode { Cell = maze.SourceCell };
            path.Push(sourceNode);

            // Vaatame järgi kõik variandid, kuhu antud positsioonilt saab minna.
            var resultNode = DoNextIteration(sourceNode);

            // Liigume tagasi algusesse tähistades leitud raja lahtrid vastavalt.
            while (resultNode != null)
            {
                resultNode.Cell.IsInPath = true;
                resultNode = resultNode.BeginningNode;
            }
        }

        /// <summary>
        /// Väätab üle järgmise taseme lahtrid. Ignoreeritakse neid lahtreid, mis
        /// on sulgetud tupikute eemaldamise abil. Samuti ei vaadata neid lahtreid, mida
        /// algoritm on juba külastanud (kuna järelikult on sinna võimalik saada lühemat
        /// teed pidi). Otsing lõpetatakse kui jõutakse sihtpunkti.
        /// </summary>
        /// <param name="previousNode">Eelmine lahter, millelt saabuti.</param>
        /// <returns>Leitud sihtpunkt.</returns>
        private PathNode DoNextIteration(PathNode previousNode)
        {
            PathNode currentNode = null;

            // Vaatame läbi kõik antud taseme rajaelemendid
            var node = previousNode;
            while (node != null)
            {
                // Vaatame üle kõik rajaelemendile vastava lahtri naabrid
                var originCell = node.BeginningNode == null ? null : node.BeginningNode.Cell;
                foreach (var cell in node.Cell.BoundedCells)
                {
                    // Kui antud suunas naabrit ei ole või tegu on lahtriga, kust just tuldi
                    if (cell == null || cell == originCell || cell.IsClosed || cell.IsVisited)
                        continue;

                    // Märgime lahtri külastatuks
                    cell.IsVisited = true;

                    // Uus element leitud lahtrile
                    var cellNode = new PathNode { BeginningNode = node, Cell = cell };

                    // Järjekorda lisame ainult antud taseme esimese (kuna ta sisaldab viiteid teistele)
                    if (currentNode == null)
                        path.Push(cellNode);

                    // Järgmised elemendid lisatakse antud taseme eelnevale elemendile
                    if (currentNode != null)
                        currentNode.NextSiblingNode = cellNode;
                    currentNode = cellNode;

                    // Kui oleme jõudnud sihtpunkti, on otsing lõppenud
                    if (cell == maze.TargetCell)
                        return cellNode;
                }

                // Kontrollime järgmist sama taseme elementi
                node = node.NextSiblingNode;
            }

            // Jätkame otsingut sügavamalt
            var nextNode = path.Peek();
            return nextNode == previousNode ? null : DoNextIteration(nextNode);
        }
    }
}