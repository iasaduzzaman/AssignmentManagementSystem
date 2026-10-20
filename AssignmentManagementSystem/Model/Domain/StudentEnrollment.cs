using System.ComponentModel.DataAnnotations.Schema;

namespace AssignmentManagementSystem.Model.Domain
{
    public class StudentEnrollment
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        [ForeignKey("ClassEntity")]
        public Guid ClassId { get; set; }
        public ClassEntity ClassEntity { get; set; } = null!;
        public Student Student { get; set; } = null!;
    }
}
