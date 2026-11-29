// CSE111 - Data Structures - Task 1
// Name: Omar Tamer Omar (عمر تامر عمر)
// ID: 225110938
// NodeList.cs

using System;

namespace Cse111Task1
{
    public class NodeList
    {
        public Node Head;
        public Node Tail;
        public int Count;

        public NodeList()
        {
            Head = null;
            Tail = null;
            Count = 0;
        }

        // O(1): put the node at the front.
        public void AddFront(int data)
        {
            Node n = new Node(data);
            n.Next = Head;
            Head = n;

            if (Tail == null)
            {
                Tail = n;
            }

            Count++;
        }

        // O(1): put the node at the end using Tail, without walking the list.
        public void AddEnd(int data)
        {
            Node n = new Node(data);

            if (Tail == null)
            {
                Head = n;
                Tail = n;
            }
            else
            {
                Tail.Next = n;
                Tail = n;
            }

            Count++;
        }

        // O(n): drop the first match. True if something was removed.
        public bool Remove(int data)
        {
            Node prev = null;
            Node cur = Head;

            while (cur != null)
            {
                if (cur.Data == data)
                {
                    if (prev == null)
                    {
                        Head = cur.Next;
                    }
                    else
                    {
                        prev.Next = cur.Next;
                    }

                    if (Tail == cur)
                    {
                        Tail = prev;
                    }

                    cur.Next = null;
                    Count--;
                    return true;
                }

                prev = cur;
                cur = cur.Next;
            }

            return false;
        }

        // O(n): turn the list around, no extra array.
        public void Reverse()
        {
            Node prev = null;
            Node cur = Head;
            Node oldHead = Head;

            while (cur != null)
            {
                Node next = cur.Next;
                cur.Next = prev;
                prev = cur;
                cur = next;
            }

            Tail = oldHead;
            Head = prev;
        }

        // O(n): write the values from head to tail, separated by spaces.
        public void Print()
        {
            Node cur = Head;
            bool first = true;

            while (cur != null)
            {
                if (!first)
                {
                    Console.Write(" ");
                }

                Console.Write(cur.Data);
                first = false;
                cur = cur.Next;
            }

            Console.WriteLine();
        }
    }
}
