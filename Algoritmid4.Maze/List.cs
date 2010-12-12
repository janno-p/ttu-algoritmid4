using System;

namespace Algoritmid4.Maze
{
    /// <summary>
    /// Dünaamiline massiiv, mis muudab sisemise massiivi suurust
    /// vastavalt vajadusele.
    /// </summary>
    /// <typeparam name="T">Suudab hoida suvalist andmetüüpi.</typeparam>
    public class List<T>
    {
        private readonly int initialSize;

        private int size;
        private T[] items;

        /// <summary>
        /// Väljastab massiivis olevate elementide arvu O(1).
        /// </summary>
        public int Length { get; private set; }

        /// <summary>
        /// Loob uue dünaamilise massiivi algse suurusega n O(1).
        /// </summary>
        /// <param name="initialSize">Massiivi algne suurus.</param>
        public List(int initialSize = 10)
        {
            this.initialSize = initialSize < 1 ? 1 : initialSize;
            size = initialSize;
            items = new T[size];
        }

        /// <summary>
        /// Lisab elemendi massiivi lõppu O(1).
        /// Amortiseeritud keerukus (keskmine keerukus üle kõigi operatsioonide
        /// väljakutsete järjestuste). Suurendamisel ja vähendamise saame konstantse
        /// keerukuse, kui massiivi suurust muudetakse alati 2 korda.
        /// </summary>
        /// <param name="item">Massiivi lisatav element.</param>
        public void Add(T item)
        {
            Length++;
            AssertSpace();
            items[Length - 1] = item;
        }

        /// <summary>
        /// Väljastab ja eemaldab viimase elemendi O(1)*.
        /// Amortiseeritud keerukus (keskmine keerukus üle kõigi operatsioonide
        /// väljakutsete järjestuste). Suurendamise ja vähendamise saame konstantse
        /// keerukuse, kui massiivi suurust muudetakse alati 2 korda.
        /// </summary>
        /// <returns>Massiivist eemaldatud viimane element.</returns>
        public T RemoveLast()
        {
            if (Length < 1)
                throw new Exception("Üritati eemaldada viimast elementi tühjast massiivist.");

            var item = items[Length - 1];
            Length--;
            AssertSpace();

            return item;
        }

        /// <summary>
        /// Väljastab väärtuse etteantud kohal O(1).
        /// </summary>
        /// <param name="index">Soovitud elemendi positsioon massiivis.</param>
        /// <returns>Antud positsioonil paikneva elemendi väärtus.</returns>
        public T Get(int index)
        {
            if (index < 0 || index >= Length)
                throw new IndexOutOfRangeException();
            return items[index];
        }

        /// <summary>
        /// Muudab väärtuse kohal i O(1).
        /// </summary>
        /// <param name="index">Muudetava väärtuse positsioon massiivis.</param>
        /// <param name="value">Uus väärtus muudetavale positsioonile.</param>
        public void Replace(int index, T value)
        {
            if (index < 0 || index >= Length)
                throw new IndexOutOfRangeException();
            items[index] = value;
        }

        /// <summary>
        /// Otsib massiivist etteantud elemendi asukoha O(n).
        /// </summary>
        /// <param name="item">Otsitav element.</param>
        /// <returns>Elemendi asukoht massiivis või -1 kui ei leitud.</returns>
        public int Find(T item)
        {
            for (var i = 0; i < Length; i++)
            {
                if (typeof(T).IsValueType)
                {
                    if (Equals(items[i], item))
                        return i;
                    continue;
                }
                if ((object)items[i] == (object)item)
                    return i;
            }
            return -1;
        }

        /// <summary>
        /// Muudab sisemise massiivi suurust vastavalt vajadusele.
        /// Kui enam kui kolmveerand massiivist on täidetud, suurendatakse mahtu 2 korda.
        /// Kui alla veerandi massiivist on täidetud, vähendatakse mahtu 2 korda.
        /// </summary>
        private void AssertSpace()
        {
            var newSize = size;
            if (Length == size)
                newSize *= 2;

            while (newSize > initialSize && 4 * Length < newSize)
                newSize = Math.Max(initialSize, newSize / 2);

            if (newSize < 1 || newSize == size)
                return;

            size = newSize;
            Array.Resize(ref items, size);
        }
    }
}