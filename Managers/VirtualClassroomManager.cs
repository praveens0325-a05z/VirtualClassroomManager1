using System;
using System.Collections.Generic;
using VirtualClassroomManager.Models;
using VirtualClassroomManager.Factories;
using VirtualClassroomManager.Observers;

namespace VirtualClassroomManager.Managers
{
    public class VirtualClassroomManager
    {
        private static readonly VirtualClassroomManager _instance = new VirtualClassroomManager();
    public static VirtualClassroomManager Instance => _instance;

    private readonly List<Classroom> _classrooms = new();
    private readonly List<IAssignmentObserver> _observers = new();

        private VirtualClassroomManager() { }

        // ----------------- Observer -----------------
        public void RegisterObserver(IAssignmentObserver observer)
        {
            if (observer != null && !_observers.Contains(observer))
                _observers.Add(observer);
        }

        private void NotifyObservers(Classroom classroom, Assignment assignment)
        {
            foreach (var obs in _observers)
                obs.OnAssignmentScheduled(classroom, assignment);
        }

        // ----------------- Classroom -----------------
        public bool AddClassroom(Classroom c)
        {
            if (c == null) throw new ArgumentNullException(nameof(c));
            if (_classrooms.Exists(x => string.Equals(x.Name, c.Name, StringComparison.OrdinalIgnoreCase)))
                return false;
            _classrooms.Add(c);
            return true;
        }

        // Overload to accept string directly
        public bool AddClassroom(string name)
        {
            var c = new Classroom(name);
            return AddClassroom(c);
        }

        public Classroom GetClassroom(string name)
        {
            return _classrooms.Find(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
        }

        public List<Classroom> GetAllClassrooms() => new List<Classroom>(_classrooms);

        // ----------------- Student -----------------
        public bool AddStudent(string id, string name, string classroomName)
        {
            var classroom = GetClassroom(classroomName);
            if (classroom == null) return false;
            var student = StudentFactory.Create(id, name);
            return classroom.AddStudent(student);
        }

        // ----------------- Assignment -----------------
        public bool ScheduleAssignment(string classroomName, string title, string details, DateTime due)
        {
            var classroom = GetClassroom(classroomName);
            if (classroom == null) return false;

            var assignment = AssignmentFactory.Create(title, details, due);
            if (classroom.AddAssignment(assignment))
            {
                NotifyObservers(classroom, assignment);
                return true;
            }
            return false;
        }

        public bool SubmitAssignment(string studentId, string classroomName, string assignmentTitle)
        {
            var classroom = GetClassroom(classroomName);
            if (classroom == null) return false;

            var assignment = classroom.GetAssignment(assignmentTitle);
            if (assignment == null) return false;

            return assignment.Submit(studentId);
        }

        // ----------------- List All -----------------
        public void ListAll()
{
    if (_classrooms.Count == 0)
    {
        Console.WriteLine("No classrooms available.");
        return;
    }

    foreach (var classroom in _classrooms)
    {
        Console.WriteLine($"\nClassroom: {classroom.Name}");

        // List students
        if (classroom.Students.Count == 0)
            Console.WriteLine("  No students enrolled.");
        else
            foreach (var s in classroom.Students)
                Console.WriteLine($"  Student: {s.Id} - {s.Name}");

        // List assignments
        if (classroom.Assignments.Count == 0)
            Console.WriteLine("  No assignments scheduled.");
        else
        {
            foreach (var a in classroom.Assignments)
            {
                Console.WriteLine($"  Assignment: {a.Title} (Due {a.DueDate:yyyy-MM-dd})");

                // Show submitted students
                if (a.SubmittedStudents.Count == 0)
                    Console.WriteLine("    No submissions yet.");
                else
                    foreach (var studentId in a.SubmittedStudents)
                        Console.WriteLine($"    Submitted by: {studentId}");
            }
        }
    }
}
    }
}