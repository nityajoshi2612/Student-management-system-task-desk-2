namespace StudentManagementCRUD;

/// <summary>Writes application activity and errors to a log file.</summary>
public static class FileLogger
{
    private static readonly string LogPath =
        Path.Combine(AppContext.BaseDirectory, "student-management.log");

    public static void Log(string message)
    {
        try
        {
            File.AppendAllText(LogPath,
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Warning: Could not write to log file: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Warning: Log access denied: {ex.Message}");
        }
    }
}
