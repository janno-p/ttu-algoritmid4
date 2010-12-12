using System;

namespace Algoritmid4.Maze
{
    /// <summary>
    /// Andmestruktuur magasin, mis hoiab oma elemente lingitud listina.
    /// Magasin tagastab elemente vastupidises järjekorras sellele, millises
    /// nad sisse anti (pinu).
    /// </summary>
    /// <typeparam name="T">Suudab hoida suvalist andmetüüpi.</typeparam>
    public class Stack<T>
    {
        /// <summary>
        /// Sisemine klass, mis võimaldab ehitada lingitud nimekirja
        /// sisseantavate andmetega.
        /// </summary>
        private class StackNode
        {
            public StackNode PreviousNode { get; set; }
            public T Value { get; set; }
        }

        /// <summary>
        /// Viimasena sisestatud element, mis omab viidet tagantpoolt järgmisena
        /// lisatud elemendile.
        /// </summary>
        private StackNode rootNode;

        /// <summary>
        /// Näitab, kas tegu on tühja magasiniga O(1).
        /// </summary>
        public bool IsEmpty { get { return rootNode == null; } }

        /// <summary>
        /// Lisab elemendi magasini (listi algusesse) O(1).
        /// </summary>
        /// <param name="item">Lisatav element.</param>
        public void Push(T item)
        {
            var node = new StackNode { Value = item };

            if (IsEmpty)
            {
                rootNode = node;
                return;
            }

            node.PreviousNode = rootNode;
            rootNode = node;
        }

        /// <summary>
        /// Eemaldab ja väljastab magasini viimasena sisestatud elemendi O(1).
        /// </summary>
        /// <returns>Magasini viimasena sisestatud element.</returns>
        public T Pop()
        {
            if (IsEmpty)
                throw new IndexOutOfRangeException("Magasin on tühi");

            var node = rootNode;
            rootNode = node.PreviousNode;

            return node.Value;
        }

        /// <summary>
        /// Väljastab magasini viimasena sisestatud elemendi, ilma seda eemaldamata O(1).
        /// </summary>
        /// <returns>Magasini viimasena sisestatud element.</returns>
        public T Peek()
        {
            if (IsEmpty)
                throw new IndexOutOfRangeException("Magasin on tühi");

            return rootNode.Value;
        }
    }
}