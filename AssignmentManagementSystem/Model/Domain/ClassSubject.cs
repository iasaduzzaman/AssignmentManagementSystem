using System.ComponentModel.DataAnnotations.Schema;

namespace AssignmentManagementSystem.Model.Domain
{
    public class ClassSubject
    {
        public Guid Id { get; set; }
        [ForeignKey("ClassEntity")]
        public Guid ClassId { get; set; }
        public Guid SubjectId { get; set; }
        public ClassEntity ClassEntity { get; set; }
        public Subject Subject { get; set; }
    }
}
