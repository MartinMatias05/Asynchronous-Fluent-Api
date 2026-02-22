using Student_API.Models.MetaData;
using System.Text.Json.Serialization;

public class Enrollment
{
    public int EnrollmentId { get; set; }

    public int StudentId { get; set; }

    [JsonIgnore]
    public Student? Student { get; set; }

    public int CourseId { get; set; }

    [JsonIgnore]
    public Course? Course { get; set; }
}