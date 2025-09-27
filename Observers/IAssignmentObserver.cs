using VirtualClassroomManager.Models;

namespace VirtualClassroomManager.Observers
{
    public interface IAssignmentObserver
    {
        void OnAssignmentScheduled(Classroom classroom, Assignment assignment);
    }
}
