namespace Student_API.Models.MetaData
{
    public class Student
    {
        public int StudentId { get; set; }
        public int StudentNumber { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }

        public List<Enrollment>? Enrollments { get; set; }
    }
}
