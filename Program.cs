using System;
namespace Algorithm
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // استدعاء السلسلة المزدوجة
            LinkedList list = new LinkedList();
            int choice;

            do
            {
                Console.WriteLine("\n===== Student System =====");
                Console.WriteLine("1. Add Student at First");
                Console.WriteLine("2. Add Student at Last");
                Console.WriteLine("3. Display Students");
                Console.WriteLine("4. Sort Students By Name (A-Z)");
                Console.WriteLine("5. Sort Students By Average");
                Console.WriteLine("6. Search Student By Average");
                Console.WriteLine("0. Exit");
                Console.Write("Enter your choice: ");

                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                    case 2:
                        Student s = new Student();

                        Console.Write("ID: ");
                        s.Id = int.Parse(Console.ReadLine());

                        Console.Write("Name: ");
                        s.Name = Console.ReadLine();

                        Console.Write("City: ");
                        s.City = Console.ReadLine();

                        Console.Write("Exam 1: ");
                        s.Exam1 = double.Parse(Console.ReadLine());

                        Console.Write("Exam 2: ");
                        s.Exam2 = double.Parse(Console.ReadLine());

                        s.CalculateAverage();

                        Console.WriteLine("Choose Grade:");
                        Console.WriteLine("0 - Fail");
                        Console.WriteLine("1 - Good");
                        Console.WriteLine("2 - Very Good");
                        Console.WriteLine("3 - Excellent");

                        s.Grade = (Grade)int.Parse(Console.ReadLine());

                        if (choice == 1)
                            list.AddFirst(s);
                        else
                            list.AddLast(s);

                        Console.WriteLine("Student added successfully.");
                        break;

                    case 3:
                        Console.WriteLine("\n--- Students List ---");
                        list.Display();
                        break;

                    case 4:
                        list.SortByName();
                        Console.WriteLine("Students sorted by name.");
                        list.Display();

                        break;

                    case 5:
                        list.SortByAverage();
                        Console.WriteLine("Students sorted by average.");
                       // list.Display();
                        break;

                    case 6:
                        Console.Write("Enter average to search: ");
                        double avg = double.Parse(Console.ReadLine());
                        list.StartSearch(avg);
                        break;

                    case 0:
                        Console.WriteLine("Program exited.");
                        break;

                    default:
                        Console.WriteLine("Invalid choice, try again.");
                        break;
                }

            } while (choice != 0);

            Console.ReadLine();
            

            // (استدعاء السلسلة الفردية (الطلب الإضافي
            /*
            SimpleLinkedList list = new SimpleLinkedList();
            int choice;

            do
            {
                Console.WriteLine("\n===== Student System (Singly Linked List) =====");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Display Students");
                Console.WriteLine("3. Sort Students By Name (A-Z)");
                Console.WriteLine("4. Sort Students By Average");
                Console.WriteLine("5. Search Student By Average (Recursive)");
                Console.WriteLine("6. Show Students Above 85");
                Console.WriteLine("7. Delete Student By ID");
                Console.WriteLine("0. Exit");
                Console.Write("Enter your choice: ");

                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Student s = new Student();

                        Console.Write("ID: ");
                        s.Id = int.Parse(Console.ReadLine());

                        Console.Write("Name: ");
                        s.Name = Console.ReadLine();

                        Console.Write("City: ");
                        s.City = Console.ReadLine();

                        Console.Write("Exam 1: ");
                        s.Exam1 = double.Parse(Console.ReadLine());

                        Console.Write("Exam 2: ");
                        s.Exam2 = double.Parse(Console.ReadLine());

                        s.CalculateAverage();

                        Console.WriteLine("Choose Grade:");
                        Console.WriteLine("0 - Fail");
                        Console.WriteLine("1 - Good");
                        Console.WriteLine("2 - Very Good");
                        Console.WriteLine("3 - Excellent");

                        s.Grade = (Grade)int.Parse(Console.ReadLine());

                        list.AddLast(s);

                        Console.WriteLine("Student added successfully.");
                        break;

                    case 2:
                        list.DisplayAll();
                        break;

                    case 3:
                        list.SortByName();
                        Console.WriteLine("Sorted by name.");
                        list.DisplayAll();
                        break;

                    case 4:
                        list.SortByAverage();
                        Console.WriteLine("Sorted by average.");
                        list.DisplayAll();
                        break;

                    case 5:
                        Console.Write("Enter average to search: ");
                        double avg = double.Parse(Console.ReadLine());
                        list.SearchRecursive(avg);
                        break;

                    case 6:
                        list.ShowAbove85();
                        break;

                    case 7:
                        Console.Write("Enter ID to delete: ");
                        int id = int.Parse(Console.ReadLine());
                        list.DeleteById(id);
                        break;

                    case 0:
                        Console.WriteLine("Program exited.");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }

            }
            while (choice != 0 );
            */
        } 
    }
}
        
