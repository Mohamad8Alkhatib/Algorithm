using System;
using System.Collections.Generic;
using System.Text;

namespace Algorithm
{
    internal class NodeSimple
    {
        public Student Data;
        public Node Next;

        public NodeSimple(Student s)
        {
            Data = s;
            Next = null;
        }
    }
}
