using AssignmentManagementSystem.Data;
using AssignmentManagementSystem.Interface;
using AssignmentManagementSystem.Model.Domain;
using Microsoft.EntityFrameworkCore;

namespace AssignmentManagementSystem.Repository
{
    public class TeacherAssignmentRepository : ITeacherAssignmentRepository
    {
        private readonly AppDbContext appDbContext;

        public TeacherAssignmentRepository(AppDbContext appDbContext) 
        {
            this.appDbContext = appDbContext;
        }
        public async Task<TeacherAssignment> CreateAsync(TeacherAssignment teacherAssignment)
        {
            await appDbContext.TeacherAssignments.AddAsync(teacherAssignment);
            await appDbContext.SaveChangesAsync();
            return teacherAssignment;
        }

        public async Task<TeacherAssignment> DeleteAsync(Guid id)
        {
            var existingteacherAssingment = await appDbContext.TeacherAssignments.FirstOrDefaultAsync(x => x.Id == id);

            if (existingteacherAssingment == null)
            {
                return null;
            }

            appDbContext.TeacherAssignments.Remove(existingteacherAssingment);
            appDbContext.SaveChanges();

            return existingteacherAssingment;
        }

        public async Task<List<TeacherAssignment>> GetAllAsync()
        {
            return await appDbContext.TeacherAssignments.ToListAsync();
        }

        public async Task<TeacherAssignment?> GetByIdAsync(Guid id)
        {
           return await appDbContext.TeacherAssignments.FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
