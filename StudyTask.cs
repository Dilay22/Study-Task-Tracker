namespace StudyTaskTracker;

internal sealed record StudyTask(int Id, string Title, string Course, DateTime DueDate, bool IsDone);
