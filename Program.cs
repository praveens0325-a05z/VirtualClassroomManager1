using System;
using System.Globalization;
using VirtualClassroomManager.Managers;
using VirtualClassroomManager.Observers;

namespace VirtualClassroomManager
{
    class Program 
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var manager = VirtualClassroomManager.Managers.VirtualClassroomManager.Instance;


            // Register notifier observer
            manager.RegisterObserver(new AssignmentNotifier());

            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n===== Virtual Classroom Manager =====");
                Console.WriteLine("1. Create Classroom");
                Console.WriteLine("2. Add Student");
                Console.WriteLine("3. Schedule Assignment");
                Console.WriteLine("4. Submit Assignment");
                Console.WriteLine("5. List Classrooms");
                Console.WriteLine("6. Exit");
                Console.Write("Choose an option: ");

                var input = Console.ReadLine();
switch (input)
{
    case "1":
        Console.Write("Enter classroom name: ");
        string cname = Console.ReadLine();
        if (manager.AddClassroom(cname))
            Console.WriteLine($"[SUCCESS] Classroom '{cname}' created.");
        else
            Console.WriteLine($"[ERROR] Classroom '{cname}' already exists.");
        break;

    case "2":
        Console.Write("Enter student ID: ");
        string sid = Console.ReadLine();
        Console.Write("Enter student name: ");
        string sname = Console.ReadLine();
        Console.Write("Enter classroom name to enroll: ");
        string cEnroll = Console.ReadLine();
        if (manager.AddStudent(sid, sname, cEnroll))
            Console.WriteLine($"[SUCCESS] Student {sid} ({sname}) added to {cEnroll}.");
        else
            Console.WriteLine($"[ERROR] Cannot add student. Check classroom name or duplicate ID.");
        break;

    case "3":
        Console.Write("Enter classroom name: ");
        string cAssign = Console.ReadLine();
        Console.Write("Enter assignment title: ");
        string title = Console.ReadLine();
        Console.Write("Enter assignment details: ");
        string details = Console.ReadLine();
        Console.Write("Enter due date (yyyy-MM-dd): ");
        DateTime due = DateTime.ParseExact(Console.ReadLine(), "yyyy-MM-dd", CultureInfo.InvariantCulture);
        if (manager.ScheduleAssignment(cAssign, title, details, due))
            Console.WriteLine($"[SUCCESS] Assignment '{title}' scheduled in {cAssign}.");
        else
            Console.WriteLine($"[ERROR] Assignment could not be scheduled. Check classroom or duplicate assignment.");
        break;

    case "4":
        Console.Write("Enter student ID: ");
        string subId = Console.ReadLine();
        Console.Write("Enter classroom name: ");
        string subClass = Console.ReadLine();
        Console.Write("Enter assignment title: ");
        string subTitle = Console.ReadLine();
    
        bool submitted = manager.SubmitAssignment(subId, subClass, subTitle);
        if (submitted)
            Console.WriteLine($"[INFO] Student {subId} submitted assignment '{subTitle}' in {subClass}");
        else
            Console.WriteLine($"[WARN] Submission failed or already submitted by {subId}");
        break;

    case "5":
        manager.ListAll();
        break;

    case "6":
        isRunning = false;
        break;

    default:
        Console.WriteLine("Invalid option, try again.");
        break;
}

            }
        }
    }
}
