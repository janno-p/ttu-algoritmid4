/* 
 * File:   Stack.h
 * Author: Janno Põldma
 *
 * Created on October 5, 2010, 12:50 PM
 */

#ifndef ANDMESTRUKTUURID_STACK_H
#define ANDMESTRUKTUURID_STACK_H

template<class T>
class Stack
{
private:
    struct StackNode
    {
        StackNode* previous_node;
        T value;
    };
    
public:
    /**
     * Loob uue tühja magasini O(1).
     */
    explicit Stack() : node(0) {}

    /**
     * Tühjendab kogu magasini sisu.
     */
    ~Stack()
    {
        while (this->node != 0)
        {
            StackNode* node = this->node;
            this->node = node->previous_node;
            delete node;
        }
    }

    /**
     * Lisab elemendi x magasini (listi algusesse) O(1).
     * @param x Lisatav element.
     */
    inline void push(T x)
    {
        StackNode* node = new StackNode;
        node->value = x;

        if (this->node == 0)
        {
            this->node = node;
            this->node->previous_node = 0;
            return;
        }

        node->previous_node = this->node;
        this->node = node;
    }

    /**
     * Eemaldab ja väljastab magasini viimasena sisestatud elemendi O(1).
     * @return Magasini viimasena sisestatud element.
     */
    inline T pop()
    {
        if (this->node == 0)
            return T(0);

        StackNode* node = this->node;
        this->node = node->previous_node;

        T value = node->value;
        delete node;
        return value;
    }

    /**
     * Näitab, kas tegu on tühja magasiniga O(1).
     * @return Väljastab true, kui magasin on tühi O(1).
     */
    inline bool is_empty() const { return node == 0; };

private:
    StackNode* node;
};

#endif // ANDMESTRUKTUURID_STACK_H