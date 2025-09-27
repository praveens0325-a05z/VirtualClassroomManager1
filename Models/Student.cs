using System;
using System.Collections.Generic;

namespace VirtualClassroomManager.Models
{
    public class Student
    {
        public string Id { get; }
        public string Name { get; private set; }
        public HashSet<string> EnrolledClassrooms { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public Student(string id, string name)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Student id is required", nameof(id));
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Student name is required", nameof(name));

            Id = id.Trim();
            Name = name.Trim();
        }

        public void Rename(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("Name cannot be empty", nameof(newName));
            Name = newName.Trim();
        }
    }
}
