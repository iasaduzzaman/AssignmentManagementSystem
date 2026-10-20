namespace AssignmentManagementSystem.Model.Domain
{
    public class ClassEntity
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public ICollection<Assignment> Assignments { get; set; }
        public ICollection<ClassSubject> ClassSubjects { get; set; }
        public ICollection<StudentEnrollment> Enrollments { get; set; }
        public ICollection<TeacherAssignment> TeacherAssignments { get; set; }
    }
}
