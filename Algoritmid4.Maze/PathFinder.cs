namespace Algoritmid4.Maze
{
    public class PathFinder
    {
        private class PathNode
        {
            public Cell Cell { get; set; }
            public int Distance { get; set; }
            public PathNode BeginningNode { get; set; }
            public PathNode NextSiblingNode { get; set; }
        }

        private readonly Maze maze;
        private readonly Stack<PathNode> path = new Stack<PathNode>();

        public PathFinder(Maze maze)
        {
            this.maze = maze;
        }

        public void Find()
        {
            maze.SourceCell.IsVisited = true;

            var sourceNode = new PathNode { Cell = maze.SourceCell, Distance = 0 };
            path.Push(sourceNode);

            var resultNode = DoNextIteration(sourceNode);
            while (resultNode != null)
            {
                resultNode.Cell.IsInPath = true;
                resultNode = resultNode.BeginningNode;
            }
        }

        private PathNode DoNextIteration(PathNode previousNode)
        {
            PathNode currentNode = null;

            var node = previousNode;
            while (node != null)
            {
                var originCell = node.BeginningNode == null ? null : node.BeginningNode.Cell;
                foreach (var cell in node.Cell.BoundedCells)
                {
                    if (cell == null || cell == originCell || cell.IsClosed || cell.IsVisited)
                        continue;

                    cell.IsVisited = true;

                    var cellNode = new PathNode { BeginningNode = node, Cell = cell, Distance = node.Distance + 1 };

                    if (currentNode == null)
                        path.Push(cellNode);

                    if (currentNode != null)
                        currentNode.NextSiblingNode = cellNode;
                    currentNode = cellNode;

                    if (cell == maze.TargetCell)
                        return cellNode;
                }

                node = node.NextSiblingNode;
            }

            var nextNode = path.Peek();
            return nextNode == previousNode ? null : DoNextIteration(nextNode);
        }
    }
}