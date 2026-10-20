namespace AssignmentManagementSystem.Model.Domain
{
    public class Subject
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public ICollection<Assignment> Assignments { get; set; }
        public ICollection<ClassSubject> ClassSubjects { get; set; }
        public ICollection<Teacher> Teachers { get; set; }
        public ICollection<Student> Students { get; set; }
    }
}
