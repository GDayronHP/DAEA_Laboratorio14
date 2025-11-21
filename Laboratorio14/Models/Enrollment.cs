namespace Laboratorio14.Models
{
    public class Enrollment
    {
        public int EnrollmentId { get; set; }

        public DateTime Date { get; set; }
        public bool Active { get; set; } = true;

        // FK hacia Student
        public int StudentId { get; set; }
        public Student Student { get; set; }

        // FK hacia Course
        public int CourseId { get; set; }
        public Course Course { get; set; }

    }

}
