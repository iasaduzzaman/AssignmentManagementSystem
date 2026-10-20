using AssignmentManagementSystem.Model.Domain;
using System.ComponentModel.DataAnnotations;

namespace AssignmentManagementSystem.Model.DTO
{
    public class UpdateAssignmentDto
    {
        [Required(ErrorMessage = "Title দিতে হবে")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(5000)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Deadline দিতে হবে")]
        public DateTime Deadline { get; set; }

        [Required]
        [Range(1, 1000, ErrorMessage = "Maxmarks ১ থেকে ১০০০ এর মধ্যে হতে হবে")]
        public int Maxmarks { get; set; }
        public string Status { get; set; } = "Draft";
        public bool AllowResubmission { get; set; } = true;
        public DateTime CreatedAt { get; set; }

    }
}
