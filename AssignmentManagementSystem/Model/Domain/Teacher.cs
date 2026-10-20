using System.ComponentModel.DataAnnotations.Schema;

namespace AssignmentManagementSystem.Model.Domain
{
    public class Teacher
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public ICollection<TeacherAssignment> TeacherAssignments { get; set; }
        public ICollection<Assignment> Assignments { get; set; }
        
    }
}
