using VirtualClassroomManager.Models;
using VirtualClassroomManager.Utils;

namespace VirtualClassroomManager.Observers
{
    public class AssignmentNotifier : IAssignmentObserver
    {
        public void OnAssignmentScheduled(Classroom classroom, Assignment assignment)
        {
            if (classroom == null || assignment == null) return;

            foreach (var student in classroom.Students)
            {
                Logger.Info($"Student {student.Id} ({student.Name}) notified about assignment '{assignment.Title}' in {classroom.Name}");
            }
        }
    }
}
