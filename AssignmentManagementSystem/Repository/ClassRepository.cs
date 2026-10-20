using AssignmentManagementSystem.Data;
using AssignmentManagementSystem.Interface;
using AssignmentManagementSystem.Model.Domain;
using Microsoft.EntityFrameworkCore;

namespace AssignmentManagementSystem.Repository
{
    public class ClassRepository : IClassRepository
    {
        private readonly AppDbContext appDbContext;
        public ClassRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        public async Task<ClassEntity> CreateAsync(ClassEntity classEntity)
        {
            await appDbContext.ClassEntities.AddAsync(classEntity);
            await appDbContext.SaveChangesAsync();
            return classEntity;
        }

        public async Task<List<ClassEntity>> GetAllAsync()
        {
            return await appDbContext.ClassEntities.Include(c => c.ClassSubjects).ThenInclude(cs => cs.Subject)
             .Include(c => c.Enrollments).ThenInclude(e => e.Student).ToListAsync();
        }

        public async Task<ClassEntity?> GetByIdAsync(Guid id)
        {
            return await appDbContext.ClassEntities.Include(c => c.ClassSubjects).ThenInclude(cs => cs.Subject)
             .Include(c => c.Enrollments).ThenInclude(e => e.Student).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<ClassEntity> UpdateAsync(Guid id, ClassEntity classEntity)
        {
            var existingClass = await appDbContext.ClassEntities.FirstOrDefaultAsync(x => x.Id == id);

            if(existingClass == null)
            {
                return null;
            }

            existingClass.Name = classEntity.Name;
            await appDbContext.SaveChangesAsync();
            return existingClass;
        }
    }
}
