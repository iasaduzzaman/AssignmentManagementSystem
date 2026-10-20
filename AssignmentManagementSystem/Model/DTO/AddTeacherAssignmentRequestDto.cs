using AssignmentManagementSystem.Model.Domain;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssignmentManagementSystem.Model.DTO
{
    public class AddTeacherAssignmentRequestDto
    {
        public Guid TeacherId { get; set; }
        public Guid ClassId { get; set; }
        public Guid SubjectId { get; set; }

    }
}
