using System;
using System.Collections.Generic;
using System.Linq;

namespace VirtualClassroomManager.Models
{
    public class Classroom
    {
        public string Name { get; }

        private readonly List<Student> _students = new List<Student>();
        private readonly List<Assignment> _assignments = new List<Assignment>();

        public IReadOnlyList<Student> Students => _students.AsReadOnly();
        public IReadOnlyList<Assignment> Assignments => _assignments.AsReadOnly();

        public Classroom(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Classroom name is required", nameof(name));
            Name = name.Trim();
        }

        public bool AddStudent(Student s)
        {
            if (s == null) throw new ArgumentNullException(nameof(s));
            if (_students.Any(x => string.Equals(x.Id, s.Id, StringComparison.OrdinalIgnoreCase))) return false;
            _students.Add(s);
            return true;
        }

        public bool AddAssignment(Assignment a)
        {
            if (a == null) throw new ArgumentNullException(nameof(a));
            if (_assignments.Any(x => string.Equals(x.Title, a.Title, StringComparison.OrdinalIgnoreCase))) return false;
            _assignments.Add(a);
            return true;
        }

        public Assignment GetAssignment(string title)
        {
            return _assignments.FirstOrDefault(x => string.Equals(x.Title, title, StringComparison.OrdinalIgnoreCase));
        }

        public Student GetStudentById(string id)
        {
            return _students.FirstOrDefault(x => string.Equals(x.Id, id, StringComparison.OrdinalIgnoreCase));
        }
    }
}
