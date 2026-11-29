// CSE111 - Data Structures - Task 1
// Program.cs  (for your own checking only - do not upload this one)

using System;

namespace Cse111Task1
{
    public class Program
    {
        public static void Main()
        {
            NodeList list = new NodeList();

            Show(0, "start", list);
            list.AddFront(20); Show(1, "AddFront(20)", list);
            list.AddFront(10); Show(2, "AddFront(10)", list);
            list.AddEnd(30);   Show(3, "AddEnd(30)", list);
            list.AddEnd(40);   Show(4, "AddEnd(40)", list);
            list.Reverse();    Show(5, "Reverse()", list);
            list.Remove(20);   Show(6, "Remove(20)", list);

            Console.WriteLine("--- edge cases ---");

            NodeList empty = new NodeList();
            empty.Reverse();
            Console.WriteLine("empty reverse: head=" + Name(empty.Head) + " tail=" + Name(empty.Tail) + " count=" + empty.Count);

            NodeList one = new NodeList();
            one.AddEnd(7);
            one.Reverse();
            Console.WriteLine("one reverse: head=" + Name(one.Head) + " tail=" + Name(one.Tail) + " count=" + one.Count);

            NodeList twice = new NodeList();
            twice.AddFront(10);
            twice.AddEnd(20);
            twice.AddEnd(30);
            twice.Reverse();
            twice.Reverse();
            Console.Write("reverse twice: ");
            twice.Print();
            Console.WriteLine("head=" + Name(twice.Head) + " tail=" + Name(twice.Tail) + " count=" + twice.Count);

            Console.WriteLine("remove missing: " + twice.Remove(99));
            twice.Remove(30);
            twice.Remove(20);
            twice.Remove(10);
            Console.WriteLine("remove all: head=" + Name(twice.Head) + " tail=" + Name(twice.Tail) + " count=" + twice.Count);
        }

        private static string Name(Node n)
        {
            return n == null ? "null" : n.Data.ToString();
        }

        private static void Show(int step, string call, NodeList list)
        {
            Console.Write(step + " " + call + " -> ");
            list.Print();
            Console.WriteLine("   head=" + Name(list.Head) + " tail=" + Name(list.Tail) + " count=" + list.Count);
        }
    }
}
