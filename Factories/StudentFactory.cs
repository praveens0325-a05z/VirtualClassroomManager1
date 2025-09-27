using VirtualClassroomManager.Models;

namespace VirtualClassroomManager.Factories
{
    public static class StudentFactory
    {
        public static Student Create(string id, string name)
        {
            return new Student(id, name);
        }
    }
}
