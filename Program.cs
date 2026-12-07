namespace StudentManagementCRUD;

public class Program
{
    private static readonly StudentManager Manager = new();

    public static void Main()
    {
        Console.WriteLine("=== Student Management CRUD Application ===");
        bool running = true;

        while (running)
        {
            ShowMenu();
            Console.Write("Choose an option: ");
            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1": AddStudent(); break;
                    case "2": ViewStudents(); break;
                    case "3": UpdateStudent(); break;
                    case "4": DeleteStudent(); break;
                    case "5": running = false; break;
                    default: Console.WriteLine("Invalid option. Please choose 1-5."); break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                FileLogger.Log($"Unexpected error: {ex}");
            }
            Console.WriteLine();
        }

        Console.WriteLine("Thank you for using the application.");
        FileLogger.Log("Application closed.");
    }

    private static void ShowMenu()
    {
        Console.WriteLine("\n1. Add Student");
        Console.WriteLine("2. View Students");
        Console.WriteLine("3. Update Student");
        Console.WriteLine("4. Delete Student");
        Console.WriteLine("5. Exit");
    }

    private static void AddStudent()
    {
        int id = ReadPositiveInt("Student ID: ");
        if (Manager.GetStudentById(id) is not null)
        {
            Console.WriteLine("A student with this ID already exists.");
            FileLogger.Log($"Duplicate student ID attempted: {id}");
            return;
        }

        string name = ReadRequiredText("Student Name: ");
        int age = ReadPositiveInt("Age: ");
        string course = ReadRequiredText("Course: ");

        if (Manager.AddStudent(new Student(id, name, age, course)))
            Console.WriteLine("Student added successfully.");
        else
            Console.WriteLine("Could not add student.");
    }

    private static void ViewStudents()
    {
        var students = Manager.GetAllStudents();
        if (students.Count == 0)
        {
            Console.WriteLine("No student records found.");
            return;
        }

        Console.WriteLine("\nStudent Records:");
        foreach (Student student in students)
            Console.WriteLine(student);
    }

    private static void UpdateStudent()
    {
        int id = ReadPositiveInt("Enter student ID to update: ");
        if (Manager.GetStudentById(id) is null)
        {
            Console.WriteLine("Student not found.");
            return;
        }

        string name = ReadRequiredText("New Name: ");
        int age = ReadPositiveInt("New Age: ");
        string course = ReadRequiredText("New Course: ");

        Console.WriteLine(Manager.UpdateStudent(id, name, age, course)
            ? "Student updated successfully."
            : "Update failed.");
    }

    private static void DeleteStudent()
    {
        int id = ReadPositiveInt("Enter student ID to delete: ");
        Console.WriteLine(Manager.DeleteStudent(id)
            ? "Student deleted successfully."
            : "Student not found.");
    }

    private static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
                return value;

            Console.WriteLine("Please enter a valid positive number.");
        }
    }

    private static string ReadRequiredText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(value))
                return value;

            Console.WriteLine("This field cannot be empty.");
        }
    }
}
