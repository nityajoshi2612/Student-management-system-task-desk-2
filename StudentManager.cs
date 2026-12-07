namespace StudentManagementCRUD;

/// <summary>Provides in-memory CRUD operations for student records.</summary>
public class StudentManager
{
    private readonly List<Student> _students = new();

    public bool AddStudent(Student student)
    {
        if (_students.Any(s => s.StudentId == student.StudentId))
            return false;

        _students.Add(student);
        FileLogger.Log($"Student created: ID {student.StudentId}");
        return true;
    }

    public IReadOnlyList<Student> GetAllStudents() => _students.AsReadOnly();

    public Student? GetStudentById(int id) =>
        _students.FirstOrDefault(s => s.StudentId == id);

    public bool UpdateStudent(int id, string name, int age, string course)
    {
        Student? student = GetStudentById(id);
        if (student is null) return false;

        student.Name = name;
        student.Age = age;
        student.Course = course;
        FileLogger.Log($"Student updated: ID {id}");
        return true;
    }

    public bool DeleteStudent(int id)
    {
        Student? student = GetStudentById(id);
        if (student is null) return false;

        _students.Remove(student);
        FileLogger.Log($"Student deleted: ID {id}");
        return true;
    }
}
