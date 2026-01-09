using System;
using System.Collections.Generic;
using System.Text;

namespace Algorithm
{
    internal class LinkedList
    {
        private Node head;
        private Node tail;

        // إضافة في البداية
        public void AddFirst(Student student)
        {
            Node newNode = new Node(student);

            if (head == null)
            {
                head = tail = newNode;
            }
            else
            {
                newNode.Next = head;
                head.Previous = newNode;
                head = newNode;
            }
        }
        // إضافة في النهاية
        public void AddLast(Student student)
        {
            Node newNode = new Node(student);

            if (tail == null)
            {
                head = tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                newNode.Previous = tail;
                tail = newNode;
            }
        }
        // لعرض الطلاب
        public void Display()
        {
            Node current = head;
            while (current != null)
            {
                Console.WriteLine($"ID: {current.Data.Id} *** Name: {current.Data.Name} *** City: {current.Data.City} *** Avg: {current.Data.Average} *** Grade: {current.Data.Grade}");
                current = current.Next;
            }
        }
        // A to Z لفرز الطلاب حسب الاسم 
        public void SortByName()
        {
            for (Node i = head; i != null; i = i.Next)
            {
                for (Node j = i.Next; j != null; j = j.Next)
                {
                    if (string.Compare(i.Data.Name, j.Data.Name) > 0)
                    {
                        Student temp = i.Data;
                        i.Data = j.Data;
                        j.Data = temp;
                    }
                }
            }
        }
        // (لفرز الطلاب حسب المحصلة (من الادنى الى الاعلى
        public void SortByAverage()
        {
            for (Node i = head; i != null; i = i.Next)
            {
                for (Node j = i.Next; j != null; j = j.Next)
                {
                    if (i.Data.Average > j.Data.Average)
                    {
                        Student temp = i.Data;
                        i.Data = j.Data;
                        j.Data = temp;
                    }
                }
            }
        }
        // البحث عن الطلبة حسب علامة محددة
        public void SearchByAverage(Node current, double avg)
        {
            if (current == null)
            {
                return;
            }

            if (current.Data.Average == avg)
            {
                Console.WriteLine("Student:" + current.Data.Name + "has this average");
            }

            SearchByAverage(current.Next, avg);
        }
        public void StartSearch(double avg)
        {
            // منبلش بحث من اول عنصر
            SearchByAverage(head, avg);
        }


    }
}
