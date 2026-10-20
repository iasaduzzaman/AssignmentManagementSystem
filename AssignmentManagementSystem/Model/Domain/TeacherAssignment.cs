using System.ComponentModel.DataAnnotations.Schema;

namespace AssignmentManagementSystem.Model.Domain
{
    public class TeacherAssignment
    {
        public Guid Id { get; set; }
        public Guid TeacherId { get; set; }
        public Teacher Teacher { get; set; } = null!;
        [ForeignKey("ClassEntity")]               
        public Guid ClassId { get; set; }
        public ClassEntity ClassEntity { get; set; } = null!;
        public Guid SubjectId { get; set; }
        public Subject Subject { get; set; } = null!;
    }
}
