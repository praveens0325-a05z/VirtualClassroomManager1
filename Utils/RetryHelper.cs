using System;
using System.Threading;

namespace VirtualClassroomManager.Utils
{
    public static class RetryHelper
    {
        public static void Retry(Action action, int maxAttempts = 3, int delayMs = 200)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    action();
                    return;
                }
                catch
                {
                    if (attempt == maxAttempts) throw;
                    Thread.Sleep(delayMs);
                }
            }
        }
    }
}
