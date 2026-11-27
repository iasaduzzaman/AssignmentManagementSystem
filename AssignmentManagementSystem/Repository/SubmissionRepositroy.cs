using AssignmentManagementSystem.Data;
using AssignmentManagementSystem.Interface;
using AssignmentManagementSystem.Model.Domain;
using Microsoft.EntityFrameworkCore;

namespace AssignmentManagementSystem.Repository
{
    public class SubmissionRepositroy : ISubmissionRepository
    {
        private readonly AppDbContext appDbContext;

        public SubmissionRepositroy(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        public async Task<Submission?> ChangeStatusAsync(Guid id, SubmissionStatus status)
        {
            var existingSubmission = await appDbContext.Submissions.FirstOrDefaultAsync(x => x.Id == id);

            if (existingSubmission == null) return null;

            existingSubmission.Status = status;
            await appDbContext.SaveChangesAsync();
            return existingSubmission;
        }

        public async Task<Submission> CreateAsync(Submission submission)
        {
            await appDbContext.Submissions.AddAsync(submission);

            await appDbContext.SaveChangesAsync();
            return submission;
        }

        public async Task<Submission> DeleteAsync(Guid id)
        {
            var existingSubmission = await appDbContext.Submissions.FirstOrDefaultAsync(x => x.Id == id);

            if (existingSubmission == null) return null;

            appDbContext.Submissions.Remove(existingSubmission);
            await appDbContext.SaveChangesAsync();
            return existingSubmission;
        }

        public async Task<List<Submission>> GetAllAsync()
        {
            return await appDbContext.Submissions.Include(s => s.Assignment).ThenInclude(a => a.ClassEntity)   
             .Include(s => s.Assignment).ThenInclude(a => a.Subject)       
             .Include(s => s.Student)
             .ToListAsync();
        }

        public Task<Submission?> GetByIdAsync(Guid id)
        {
            return appDbContext.Submissions.Include(s => s.Assignment).ThenInclude(a => a.ClassEntity)
             .Include(s => s.Assignment).ThenInclude(a => a.Subject)
             .Include(s => s.Student).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Submission?> GetExistingAsync(Guid assignmentId, Guid studentId)
        {
            return await appDbContext.Submissions
                .FirstOrDefaultAsync(s=>s.AssignmentId == assignmentId && s.StudentId == studentId);
        }

        public async Task<Submission?> GradeAsync(Guid id, int marks, string? feedback, Guid teacherId)
        {
            var existingSubmission = await appDbContext.Submissions.Include(s => s.Assignment)
             .FirstOrDefaultAsync(x => x.Id == id);

            if (existingSubmission == null) return null;

            existingSubmission.Marks = marks;
            existingSubmission.Feedback = feedback;
            existingSubmission.Status = SubmissionStatus.Graded;
            existingSubmission.GradedAt = DateTime.UtcNow;
            existingSubmission.GradedByTeacherId = teacherId;

            await appDbContext.SaveChangesAsync();
            return existingSubmission;
        }
    }
}
