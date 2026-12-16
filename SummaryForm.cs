namespace StudyTaskTracker
{
    public partial class SummaryForm : Form
    {
        public SummaryForm()
        {
            InitializeComponent();
        }

        internal SummaryForm(int total, int completed) : this()
        {
            totalLabel.Text = $"Total tasks: {total}";
            pendingLabel.Text = $"Pending: {total - completed}";
            completedLabel.Text = $"Completed: {completed}";
        }
    }
}
