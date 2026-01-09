using System;
using System.Collections.Generic;
using System.Text;

namespace Algorithm
{
    internal class Node
    {
        public Student Data;
        public Node Next;
        public Node Previous;
        public Node(Student student)
        {
            Data = student;
            Next = null;
            Previous = null;
        }
    }
}
