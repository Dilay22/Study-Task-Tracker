using System.Globalization;
using Microsoft.Data.Sqlite;

namespace StudyTaskTracker;

internal sealed class TaskRepository
{
    private static readonly string DataFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "StudyTaskTracker");

    private static SqliteConnection Open()
    {
        Directory.CreateDirectory(DataFolder);
        var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(DataFolder, "tasks.db")
        }.ToString());
        try
        {
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    public void Initialize()
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Tasks (
                Id INTEGER PRIMARY KEY,
                Title TEXT NOT NULL,
                Course TEXT NOT NULL,
                DueDate TEXT NOT NULL,
                IsDone INTEGER NOT NULL CHECK (IsDone IN (0, 1))
            )
            """;
        command.ExecuteNonQuery();
    }

    public List<StudyTask> GetAll()
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Title, Course, DueDate, IsDone FROM Tasks ORDER BY Id";
        using var reader = command.ExecuteReader();
        var tasks = new List<StudyTask>();
        while (reader.Read())
        {
            tasks.Add(new StudyTask(
                reader.GetInt32(0), reader.GetString(1), reader.GetString(2),
                DateTime.ParseExact(reader.GetString(3), "yyyy-MM-dd", CultureInfo.InvariantCulture),
                reader.GetBoolean(4)));
        }
        return tasks;
    }

    public void Save(StudyTask task)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        if (task.Id == 0)
        {
            command.CommandText = """
                INSERT INTO Tasks (Title, Course, DueDate, IsDone)
                VALUES ($title, $course, $dueDate, $done)
                """;
        }
        else
        {
            command.CommandText = """
                UPDATE Tasks SET Title = $title, Course = $course, DueDate = $dueDate, IsDone = $done
                WHERE Id = $id
                """;
            command.Parameters.AddWithValue("$id", task.Id);
        }
        command.Parameters.AddWithValue("$title", task.Title);
        command.Parameters.AddWithValue("$course", task.Course);
        command.Parameters.AddWithValue("$dueDate", task.DueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$done", task.IsDone ? 1 : 0);
        command.ExecuteNonQuery();
    }

    public void MarkDone(int id)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Tasks SET IsDone = 1 WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Tasks WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }
}
