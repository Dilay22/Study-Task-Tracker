namespace StudyTaskTracker
{
    public partial class TaskEditorForm : Form
    {
        private readonly Func<StudyTask, bool>? _save;
        private readonly int _id;

        public TaskEditorForm()
        {
            InitializeComponent();
        }

        internal TaskEditorForm(StudyTask? existing, Func<StudyTask, bool> save) : this()
        {
            _save = save;
            _id = existing?.Id ?? 0;
            Text = existing is null ? "Add Task" : "Edit Task";

            if (existing is not null)
            {
                titleTextBox.Text = existing.Title;
                courseTextBox.Text = existing.Course;
                dueDatePicker.Value = existing.DueDate;
                completedCheckBox.Checked = existing.IsDone;
            }
        }

        private void Save_Click(object? sender, EventArgs e)
        {
            string title = titleTextBox.Text.Trim();
            string course = courseTextBox.Text.Trim();
            if (title.Length == 0 || course.Length == 0)
            {
                MessageBox.Show(this, "Enter a task title and a course name.", "Missing information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                (title.Length == 0 ? titleTextBox : courseTextBox).Focus();
                return;
            }

            if (_save?.Invoke(new StudyTask(_id, title, course, dueDatePicker.Value.Date, completedCheckBox.Checked)) == true)
                DialogResult = DialogResult.OK;
        }
    }
}
