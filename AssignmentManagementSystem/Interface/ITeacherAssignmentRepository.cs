using AssignmentManagementSystem.Model.Domain;

namespace AssignmentManagementSystem.Interface
{
    public interface ITeacherAssignmentRepository
    {
        Task<List<TeacherAssignment>> GetAllAsync();
        Task<TeacherAssignment?> GetByIdAsync(Guid id);
        Task<TeacherAssignment> CreateAsync(TeacherAssignment teacherAssignment);
        Task<TeacherAssignment> DeleteAsync(Guid id);
    }
}
