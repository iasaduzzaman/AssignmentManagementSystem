using AssignmentManagementSystem.Model.Domain;

namespace AssignmentManagementSystem.Interface
{
    public interface IClassRepository
    {
        Task<List<ClassEntity>> GetAllAsync();
        Task<ClassEntity?> GetByIdAsync(Guid id);
        Task<ClassEntity> CreateAsync(ClassEntity classEntity);
        Task<ClassEntity> UpdateAsync(Guid id, ClassEntity classEntity);
    }
}
