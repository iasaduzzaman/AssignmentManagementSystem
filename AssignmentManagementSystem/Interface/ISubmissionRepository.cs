using AssignmentManagementSystem.Model.Domain;

namespace AssignmentManagementSystem.Interface
{
    public interface ISubmissionRepository
    {
        Task<List<Submission>> GetAllAsync();
        Task<Submission?> GetByIdAsync(Guid id);
        Task<Submission> CreateAsync(Submission submission);
        Task<Submission?> GetExistingAsync(Guid assignmentId, Guid studentId);
        Task<Submission?> GradeAsync(Guid id, int marks, string? feedback, Guid teacherId);
        Task<Submission?> ChangeStatusAsync(Guid id, SubmissionStatus status);
        Task<Submission> DeleteAsync(Guid id);

    }
}
