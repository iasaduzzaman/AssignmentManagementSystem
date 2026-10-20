using System.ComponentModel.DataAnnotations;

namespace AssignmentManagementSystem.Model.DTO
{
    //classDto
    public class AddClassDto
    {
        public Guid Id { get; set;  }
        [Required(ErrorMessage = "Class এর নাম দিতে হবে")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
    }
    public class ClassResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int TotalStudents { get; set; }
        public int TotalSubjects { get; set; }
        public List<string> Subjects { get; set; } = new();
        public List<string> Students { get; set; } = new();
    }

    public class UpdateClassDto
    {
        [Required(ErrorMessage = "Class এর নাম দিতে হবে")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
    }

    public class AddSubmissionDto
    {
        [Required]
        public Guid AssignmentId { get; set; }
        public Guid StudentId { get; set; }

        [Required(ErrorMessage = "উত্তর লিখতে হবে")]
        [MaxLength(10000)]
        public string SubmissionText { get; set; } = string.Empty;
    }

    public class SubmissionResponseDto
    {
        public Guid Id { get; set; }
        public Guid AssignmentId { get; set; }
        public string AssignmentTitle { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public Guid StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string? SubmissionText { get; set; }
        public DateTime SubmittedAt { get; set; }
        public string Status { get; set; } = string.Empty;
        public int? Marks { get; set; }
        public string? Feedback { get; set; }
        public DateTime? GradedAt { get; set; }
    }
    // Teacher grade দিতে 
    public class GradeSubmissionDto
    {
        [Required]
        public Guid TeacherId { get; set; }

        [Required]
        [Range(0, 1000)]
        public int Marks { get; set; }

        [MaxLength(2000)]
        public string? Feedback { get; set; }
    }
    // Status পরিবর্তন করতে 
    public class ChangeStatusDto
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }
}
