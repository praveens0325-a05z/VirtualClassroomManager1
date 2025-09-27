using System;

namespace VirtualClassroomManager.Utils
{
    public static class Logger
    {
        public static void Info(string message)
        {
            Console.WriteLine($"[INFO] {message}");
        }
    }
}
