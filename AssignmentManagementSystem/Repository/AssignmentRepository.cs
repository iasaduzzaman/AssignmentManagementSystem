using AssignmentManagementSystem.Data;
using AssignmentManagementSystem.Interface;
using AssignmentManagementSystem.Model.Domain;
using Microsoft.EntityFrameworkCore;

namespace AssignmentManagementSystem.Repository
{
    public class AssignmentRepository : IAssignmentRepository
    {
        private readonly AppDbContext appDbContext;

        public AssignmentRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        public async Task<Assignment> CreateAsync(Assignment assignment)
        {
            await appDbContext.Assignments.AddAsync(assignment);
            await appDbContext.SaveChangesAsync();
            return assignment;
        }

        public async Task<Assignment> DeleteAsync(Guid id)
        {
           var existingAssingment = await appDbContext.Assignments.FirstOrDefaultAsync(x => x.Id == id);

            if(existingAssingment == null)
            {
                return null;
            }

            appDbContext.Assignments.Remove(existingAssingment);
            await appDbContext.SaveChangesAsync();

            return existingAssingment;
        }

        public async Task<List<Assignment>> GetAllAsync()
        {
           return await appDbContext.Assignments.ToListAsync();
        }

        public async Task<Assignment?> GetByIdAsync(Guid id)
        {
            return await appDbContext.Assignments.FirstOrDefaultAsync(x => x.Id == id); 
        }

        public async Task<Assignment> UpdateAsync(Guid id, Assignment assignment)
        {
           var existingAssignment = await appDbContext.Assignments.FirstOrDefaultAsync(x => x.Id == id);

           if(existingAssignment == null)
            {
                return null;
            }

            existingAssignment.Title = assignment.Title;
            existingAssignment.Description = assignment.Description;
            existingAssignment.Deadline = assignment.Deadline;
            existingAssignment.Maxmarks = assignment.Maxmarks;
            existingAssignment.Status = assignment.Status;
            existingAssignment.AllowResubmission = assignment.AllowResubmission;
            existingAssignment.CreatedAt = assignment.CreatedAt;

            await appDbContext.SaveChangesAsync();
            return existingAssignment;
        }
    }
}
