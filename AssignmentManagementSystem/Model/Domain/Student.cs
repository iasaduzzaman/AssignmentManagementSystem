using System.ComponentModel.DataAnnotations.Schema;

namespace AssignmentManagementSystem.Model.Domain
{
    public class Student
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid SubjectId { get; set; }
        public Subject Subject { get; set; }
        public ICollection<StudentEnrollment> Enrollments { get; set; }
        public ICollection<Submission> Submissions { get; set; }

    }
}
