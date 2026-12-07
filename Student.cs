namespace StudentManagementCRUD;

/// <summary>Represents a student record.</summary>
public class Student
{
    public int StudentId { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public string Course { get; set; }

    public Student(int studentId, string name, int age, string course)
    {
        StudentId = studentId;
        Name = name;
        Age = age;
        Course = course;
    }

    public override string ToString() =>
        $"ID: {StudentId} | Name: {Name} | Age: {Age} | Course: {Course}";
}
