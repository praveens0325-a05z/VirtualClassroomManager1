using System;
using VirtualClassroomManager.Models;

namespace VirtualClassroomManager.Factories
{
    public static class AssignmentFactory
    {
        public static Assignment Create(string title, string details, DateTime dueDate)
        {
            return new Assignment(title, details, dueDate);
        }
    }
}
