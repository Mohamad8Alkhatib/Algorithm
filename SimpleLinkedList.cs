using System;
using System.Collections.Generic;
using System.Text;

namespace Algorithm
{
    internal class SimpleLinkedList
    {
        private Node head;

        // إضافة في البداية
        public void AddFirst(Student s)
        {
            Node newNode = new Node(s);
            newNode.Next = head;
            head = newNode;
        }

        // إضافة في النهاية
        public void AddLast(Student s)
        {
            Node newNode = new Node(s);

            if (head == null)
            {
                head = newNode;
                return;
            }

            Node current = head;
            while (current.Next != null)
            {
                current = current.Next;
            }
            current.Next = newNode;
        }

        //  عرض كل الطلاب
        public void DisplayAll()
        {
            Node current = head;
            int count = 1;

            while (current != null)
            {
                Console.WriteLine($"[{count}] {current.Data.Name} - {current.Data.Average}");
                current = current.Next;
                count++;
            }
        }

        // عرض حسب الاسم
        public void SortByName()
        {
            if (head == null || head.Next == null) return;

            bool swapped;
            do
            {
                swapped = false;
                Node current = head;

                while (current.Next != null)
                {
                    if (string.Compare(current.Data.Name, current.Next.Data.Name) > 0)
                    {
                        // تبديل البيانات فقط
                        Student temp = current.Data;
                        current.Data = current.Next.Data;
                        current.Next.Data = temp;
                        swapped = true;
                    }
                    current = current.Next;
                }
            } while (swapped);
        }

        public void SearchMark(double mark)
        {
            Console.WriteLine($"\n The Student with mark{mark}:");

            Node current = head;
            bool found = false;

            while (current != null)
            {
                if (current.Data.Exam1 == mark || current.Data.Exam2 == mark)
                {
                    Console.WriteLine($"- {current.Data.Name}");
                    found = true;
                }
                current = current.Next;
            }

            if (!found)
                Console.WriteLine("Not Found Student");
        }

        //  البحث عن معدل محدد
        public void SearchAvg(double avg)
        {
            Console.WriteLine($"\n The student with Avg{avg}:");

            Node current = head;
            bool found = false;

            while (current != null)
            {
                if (current.Data.Average == avg)
                {
                    Console.WriteLine($"- {current.Data.Name} (Avg: {current.Data.Average})");
                    found = true;
                }
                current = current.Next;
            }

            if (!found)
                Console.WriteLine("Not Found Student");
        }

        //  فرز حسب المعدل
        public void SortByAverage()
        {
            if (head == null || head.Next == null) return;

            Node current = head;
            while (current != null)
            {
                Node minNode = current;
                Node nextNode = current.Next;

                while (nextNode != null)
                {
                    if (nextNode.Data.Average < minNode.Data.Average)
                    {
                        minNode = nextNode;
                    }
                    nextNode = nextNode.Next;
                }

                // تبديل البيانات
                if (minNode != current)
                {
                    Student temp = current.Data;
                    current.Data = minNode.Data;
                    minNode.Data = temp;
                }

                current = current.Next;
            }
        }

        //  البحث العودي عن معدل
        public void SearchRecursive(double target)
        {
            Console.WriteLine($"\n The Student with avg{target}:");
            SearchHelper(head, target);
        }

        private void SearchHelper(Node current, double target)
        {
            if (current == null) return;

            if (current.Data.Average == target)
            {
                Console.WriteLine($"  - {current.Data.Name}");
            }

            SearchHelper(current.Next, target);
        }

        //  حذف طالب برقم
        public void DeleteById(int id)
        {
            if (head == null) return;

            // إذا كان الرأس هو المطلوب حذفه
            if (head.Data.Id == id)
            {
                head = head.Next;
                Console.WriteLine("Delet Complited");
                return;
            }

            Node current = head;
            while (current.Next != null)
            {
                if (current.Next.Data.Id == id)
                {
                    current.Next = current.Next.Next;
                    Console.WriteLine("Delet Complited");
                    return;
                }
                current = current.Next;
            }

            Console.WriteLine("The ID not found");
        }

        //  عرض الطلاب فوق 85
        public void ShowAbove85()
        {
            Console.WriteLine("\n The studen with avg greater than 85:");
            Node current = head;
            bool found = false;

            while (current != null)
            {
                if (current.Data.Average > 85)
                {
                    Console.WriteLine($"  - {current.Data.Name}: {current.Data.Average}");
                    found = true;
                }
                current = current.Next;
            }

            if (!found)
                Console.WriteLine("Student with avg greaterthan 85 not found");
        }
    }
}