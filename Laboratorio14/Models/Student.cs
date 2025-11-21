namespace Laboratorio14.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        // FK hacia Grade
        public int GradeId { get; set; }
        public Grade Grade { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public bool Active { get; set; } = true;

    }

}
