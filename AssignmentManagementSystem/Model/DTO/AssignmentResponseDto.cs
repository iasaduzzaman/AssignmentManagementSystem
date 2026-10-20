namespace AssignmentManagementSystem.Model.DTO
{
    public class AssignmentResponseDto
    {
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public Guid ClassId { get; set; }
        public Guid SubjectId { get; set; }
        public Guid TeacherId { get; set; }
        public DateTime Deadline { get; set; }
        public int Maxmarks { get; set; }
        public string Status { get; set; }
        public bool AllowResubmission { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}
