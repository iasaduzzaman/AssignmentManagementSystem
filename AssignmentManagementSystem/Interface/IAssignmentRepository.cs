using AssignmentManagementSystem.Model.Domain;

namespace AssignmentManagementSystem.Interface
{
    public interface IAssignmentRepository
    {
        Task<List<Assignment>>GetAllAsync();
        Task<Assignment?> GetByIdAsync(Guid id);
        Task<Assignment> CreateAsync(Assignment assignment);
        Task<Assignment> UpdateAsync(Guid id, Assignment assignment);
        Task<Assignment> DeleteAsync (Guid id);
    }
}
