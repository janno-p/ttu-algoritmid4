/* 
 * File:   priority_list.h
 * Author: Janno Põldma
 *
 * Created on October 5, 2010, 2:28 PM
 */

#ifndef ANDMESTRUKTUURID_PRIORITY_LIST_H
#define ANDMESTRUKTUURID_PRIORITY_LIST_H

#include "list.h"

template<class T>
class PriorityList
{
public:
    /**
     * Loob prioriteetjärjekorra O(1).
     */
    explicit PriorityList() : list(10)
    {
        // Esimene element jääb kasutamata.
        list.add(T(0));
    }

    /**
     * Lisab elemendi x prioriteetjärjekorda O(lg n).
     * @param x Lisatav element.
     */
    inline void enqueue(T x)
    {
        list.add(x);
        int index = list.length() - 1;
        while (index > 0)
            index = swap_with_parent(index);
    }

    /**
     * Väljastab ja eemaldab minimaalse elemendi O(lg n).
     * @return Eemaldatud minimaalne element.
     */
    inline T dequeue()
    {
        if (is_empty())
            return T(0);

        int index = 1;
        T value = list.get(index);
        list.replace(index, list.remove_last());

        while (index > 0)
            index = swap_with_child(index);

        return value;
    }

    /**
     * Näitab, kas prioriteetjärjekord on tühi O(1).
     * @return Väljastab true, kui prioriteetjärjekord on tühi.
     */
    inline bool is_empty() const { return list.length() == 1; }

private:
    inline int parent(int index) { return index / 2; }
    inline int left_child(int index) { return 2 * index; }
    inline int right_child(int index) { return 2 * index + 1; }

    inline int swap_with_parent(int index)
    {
        T value = list.get(index);

        int parent_index = parent(index);
        T parent_value = list.get(parent_index);

        if (parent_value < value)
            return 0;

        return make_swap(index, parent_index, value, parent_value);
    }

    inline int swap_with_child(int index)
    {
        T value = list.get(index);

        int child_index = get_smaller_child(index);
        if (child_index == 0)
            return 0;

        T child_value = list.get(child_index);
        if (child_value > value)
            return 0;

        return make_swap(index, child_index, value, child_value);
    }

    inline int make_swap(int index1, int index2, int value1, int value2)
    {
        list.replace(index1, value2);
        list.replace(index2, value1);
        return index2;
    }

    inline int get_smaller_child(int index)
    {
        int left_child_index = left_child(index);
        int right_child_index = right_child(index);

        if (left_child_index >= list.length())
            return 0;

        if (right_child_index >= list.length() || list.get(right_child_index) >= list.get(left_child_index))
            return left_child_index;

        return right_child_index;
    }

    List<T> list;
};

#endif // ANDMESTRUKTUURID_PRIORITY_LIST_H