using System.ComponentModel.DataAnnotations.Schema;

namespace AssignmentManagementSystem.Model.Domain
{
    public enum AssignmentStatus
    {
        Draft,
        Published
    }
    public class Assignment
    {
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime Deadline { get; set; }
        public int Maxmarks { get; set; }
        public AssignmentStatus Status { get; set; } = AssignmentStatus.Draft;
        public bool AllowResubmission { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdateAt { get; set; }
        public Guid TeacherId { get; set; }
        public Teacher Teacher { get; set; } = null!;
        public Guid SubjectId { get; set; }
        public Subject Subject { get; set; } = null!;
        [ForeignKey("ClassEntity")]
        public Guid ClassId { get; set; }
        public ClassEntity ClassEntity { get; set; } = null!;
        public ICollection<Submission> Submissions { get; set; }
    }
}
