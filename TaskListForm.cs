using System.Globalization;
using System.Text;
using Microsoft.Data.Sqlite;

namespace StudyTaskTracker
{
    public partial class TaskListForm : Form
    {
        private readonly TaskRepository _repository;
        private List<StudyTask> _tasks = [];
        private List<StudyTask> _visibleTasks = [];
        private bool _initialized;

        public TaskListForm()
        {
            _repository = new TaskRepository();
            InitializeComponent();
            _status.SelectedIndex = 0;
            _sort.SelectedIndex = 0;
        }

        private void Add_Click(object? sender, EventArgs e) => OpenEditor(null);
        private void Edit_Click(object? sender, EventArgs e) => WithSelected(OpenEditor);
        private void Refresh_Click(object? sender, EventArgs e) => Reload();
        private void Summary_Click(object? sender, EventArgs e) => ShowSummary();
        private void Help_Click(object? sender, EventArgs e) => ShowHelp();
        private void Filters_Changed(object? sender, EventArgs e) => RefreshGrid();
        private void TaskListForm_Shown(object? sender, EventArgs e) => Reload();

        private void EnsureDatabase()
        {
            if (_initialized) return;
            _repository.Initialize();
            _initialized = true;
        }

        private void Reload()
        {
            TryDatabaseAction("load the task list", () =>
            {
                EnsureDatabase();
                _tasks = _repository.GetAll();
                RefreshGrid();
            });
        }

        private void RefreshGrid()
        {
            string search = _search.Text.Trim();
            var matching = _tasks.Where(task =>
                task.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                task.Course.Contains(search, StringComparison.OrdinalIgnoreCase));
            matching = _status.SelectedIndex switch
            {
                1 => matching.Where(task => !task.IsDone),
                2 => matching.Where(task => task.IsDone),
                _ => matching
            };
            _visibleTasks = (_sort.SelectedIndex switch
            {
                1 => matching.OrderByDescending(task => task.DueDate).ThenBy(task => task.Title),
                2 => matching.OrderBy(task => task.Title, StringComparer.CurrentCultureIgnoreCase),
                _ => matching.OrderBy(task => task.DueDate).ThenBy(task => task.Title)
            }).ToList();

            _grid.Rows.Clear();
            foreach (StudyTask task in _visibleTasks)
            {
                int rowIndex = _grid.Rows.Add(task.Title, task.Course, task.DueDate.ToShortDateString(),
                    task.IsDone ? "Completed" : "Pending");
                _grid.Rows[rowIndex].Tag = task;
            }
            _count.Text = $"Showing {_visibleTasks.Count} of {_tasks.Count}";
        }

        private void OpenEditor(StudyTask? task)
        {
            using var editor = new TaskEditorForm(task, updated =>
                TryDatabaseAction("save this task", () =>
                {
                    EnsureDatabase();
                    _repository.Save(updated);
                }, Form.ActiveForm ?? this));

            if (editor.ShowDialog(this) == DialogResult.OK)
                Reload();
        }

        private void WithSelected(Action<StudyTask> action)
        {
            if (_grid.CurrentRow?.Tag is StudyTask task)
                action(task);
            else
                MessageBox.Show(this, "Select a task in the list first.", "Select a task",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Delete_Click(object? sender, EventArgs e)
        {
            WithSelected(task =>
            {
                var answer = MessageBox.Show(this, $"Delete “{task.Title}”?", "Delete task",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                if (answer == DialogResult.Yes && TryDatabaseAction("delete this task", () => _repository.Delete(task.Id)))
                    Reload();
            });
        }

        private void MarkDone_Click(object? sender, EventArgs e)
        {
            WithSelected(task =>
            {
                if (task.IsDone)
                {
                    MessageBox.Show(this, "This task is already completed.", "Completed");
                    return;
                }

                if (TryDatabaseAction("mark this task as done", () => _repository.MarkDone(task.Id)))
                    Reload();
            });
        }

        private void Export_Click(object? sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog { Filter = "CSV files (*.csv)|*.csv", FileName = "study-tasks.csv" };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                using (var writer = new StreamWriter(dialog.FileName, false, new UTF8Encoding(true)))
                {
                    writer.WriteLine("Title,Course,DueDate,Status");
                    foreach (StudyTask task in _visibleTasks)
                    {
                        string date = task.DueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                        writer.WriteLine($"{CsvField(task.Title)},{CsvField(task.Course)},{date},{(task.IsDone ? "Completed" : "Pending")}");
                    }
                }
                MessageBox.Show(this, "The displayed task list was exported.", "Export complete");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, "The CSV file could not be written. Try a different location.", "Export failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string CsvField(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";

        private void ShowSummary()
        {
            using var form = new SummaryForm(_tasks.Count, _tasks.Count(task => task.IsDone));
            form.ShowDialog(this);
        }

        private void ShowHelp()
        {
            using var form = new HelpForm();
            form.ShowDialog(this);
        }

        private bool TryDatabaseAction(string action, Action work, IWin32Window? owner = null)
        {
            try
            {
                work();
                return true;
            }
            catch (Exception ex) when (ex is SqliteException or IOException or UnauthorizedAccessException or FormatException)
            {
                MessageBox.Show(owner ?? this, $"The app could not {action}. Check the local database and try again.",
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
