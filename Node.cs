// CSE111 - Data Structures - Task 1
// Node.cs

using System;

namespace Cse111Task1
{
    public class Node
    {
        public int Data;
        public Node Next;

        public Node(int data)
        {
            Data = data;
            Next = null;
        }
    }
}
