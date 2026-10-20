using System.ComponentModel.DataAnnotations.Schema;

namespace AssignmentManagementSystem.Model.Domain
{
    public enum SubmissionStatus
    {
        Submitted,
        Late,
        UnderReview,
        Graded,
        ReturnedForResubmission
    }
    public class Submission
    {
        public Guid Id { get; set; }
        public string? SubmissionText { get; set; }
        public DateTime SubmittedAt { get; set; }
        public SubmissionStatus Status { get; set; } = SubmissionStatus.Submitted;
        public int? Marks { get; set; }
        public string? Feedback { get; set; }
        public Guid AssignmentId { get; set; }
        public Assignment Assignment { get; set; } = null!;
        public Guid StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public string? ClassName { get; set; }
        public string? SubjectName { get; set; }
        public Guid? GradedByTeacherId { get; set; }
        public Teacher? GradedByTeacher { get; set; }
        public DateTime? GradedAt { get; set; }

    }
}
