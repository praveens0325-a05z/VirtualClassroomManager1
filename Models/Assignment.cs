using System;
using System.Collections.Generic;

namespace VirtualClassroomManager.Models
{
    public class Assignment
    {
        public string Title { get; }
        public string Details { get; }
        public DateTime DueDate { get; }

        // Tracks which students have submitted
        private readonly HashSet<string> _submittedStudents = new(StringComparer.OrdinalIgnoreCase);

        // Expose submitted students as read-only
        public IReadOnlyCollection<string> SubmittedStudents => _submittedStudents;

        public Assignment(string title, string details, DateTime dueDate)
        {
            if (string.IsNullOrWhiteSpace(title)) 
                throw new ArgumentException("Title is required", nameof(title));
            
            Title = title.Trim();
            Details = details?.Trim() ?? string.Empty;
            DueDate = dueDate;
        }

        // Marks a student's submission
        public bool Submit(string studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId)) 
                throw new ArgumentException("Student ID is required", nameof(studentId));

            return _submittedStudents.Add(studentId.Trim());
        }

        // Checks if a specific student has submitted
        public bool HasSubmitted(string studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId)) return false;
            return _submittedStudents.Contains(studentId.Trim());
        }
    }
}
