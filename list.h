/* 
 * File:   List.h
 * Author: Janno Põldma
 *
 * Created on October 5, 2010, 1:22 PM
 */

#ifndef ANDMESTRUKTUURID_LIST_H
#define ANDMESTRUKTUURID_LIST_H

template<class T>
class List
{
public:
    /**
     * Loob dünaamilise massiivi algse suurusega n O(1).
     * @param initial_size Massiivi algne suurus.
     */
    explicit List(int initial_size) : size(1), min_size(initial_size), used_size(0), items(0)
    {
        if (min_size < 1)
            min_size = 1;
        size = min_size;
        items = (T*)calloc(size, sizeof(T));
    }

    /**
     * Tühjendab kogu massiivi sisu.
     */
    ~List()
    {
        free(items);
    }

    /**
     * Lisab elemendi x massiivi lõppu O(1).
     * Amortiseeritud keerukus (keskmine keerukus üle kõigi operatsioonide
     * väljakutsete järjestuste). Suurendamisel ja vähendamisel saame konstantse
     * keerukuse, kui massiivi suurust muudetakse alati 2 korda.
     * @param x Massiivi lisatav element.
     */
    inline void add(T x)
    {
        used_size++;
        assert_space();
        items[used_size - 1] = x;
    }

    /**
     * Väljastab ja eemaldab viimase elemendi O(1)*.
     * Amortiseeritud keerukus (keskmine keerukus üle kõigi operatsioonide
     * väljakutsete järjestuste). Suurendamisel ja vähendamisel saame konstantse
     * keerukuse, kui massiivi suurust muudetakse alati 2 korda.
     * @return Massiivist eemaldatud viimane element.
     */
    inline T remove_last()
    {
        if (used_size < 1)
            return T(0);
        
        T item = items[used_size - 1];
        used_size--;
        assert_space();
        return item;
    }

    /**
     * Väljastab väärtuse kohal i O(1).
     * @param i Soovitud elemendi positsioon massiivis.
     * @return Antud positsioonil paikneva elemendi väärtus.
     */
    inline T get(int i)
    {
        return i >= 0 && i < used_size ? items[i] : T(0);
    }

    /**
     * Muudab väärtuse kohal i O(1).
     * @param i Muudetava väärtuse positsioon massiivis.
     * @param x Uus väärtus muudetavale positsioonile.
     */
    inline void replace(int i, T x)
    {
        if (i >= 0 && i < used_size)
            items[i] = x;
    }

    /**
     * Väljastab massiivis olevate elementide arvu O(1).
     * @return Massiivis olevate elementide arv.
     */
    inline int length() const { return used_size; }

private:
    inline void assert_space()
    {
        int newSize = size;

        if (used_size == size)
            newSize *= 2;

        while (newSize > min_size && 4 * used_size < newSize)
            newSize = std::max(min_size, newSize / 2);

        if (newSize < 1 || newSize == size)
            return;

        size = newSize;
        items = (T*)realloc(items, size * sizeof(T));
    }

    int size;
    int min_size;
    int used_size;
    
    T* items;
};

#endif // ANDMESTRUKTUURID_LIST_H