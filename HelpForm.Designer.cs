#nullable disable
using System.Windows.Forms;

namespace StudyTaskTracker
{
    partial class HelpForm
    {
        private void InitializeComponent()
        {
            this.instructionsLabel = new System.Windows.Forms.Label();
            this.closeButton = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.instructionsLabel.Location = new System.Drawing.Point(16, 16);
            this.instructionsLabel.Name = "instructionsLabel";
            this.instructionsLabel.Size = new System.Drawing.Size(365, 18);
            this.instructionsLabel.Text = "Study Task Tracker\r\n\r\nUse Add to enter a title, course, and due date.\r\nSelect a task to edit, delete, or mark it done.\r\nSearch by title or course and filter by status.\r\nSummary counts all tasks. Export CSV saves the displayed list.\r\n\r\nBuilt with C# Windows Forms and SQLite.";
            this.instructionsLabel.AutoSize = true;
            this.instructionsLabel.MaximumSize = new System.Drawing.Size(365, 0);
            this.instructionsLabel.TabIndex = 0;

            this.closeButton.Location = new System.Drawing.Point(16, 201);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(78, 28);
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.closeButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.closeButton.TabIndex = 1;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(410, 254);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.instructionsLabel);
            this.Name = "HelpForm";
            this.Text = "Help / About";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.AcceptButton = this.closeButton;
            this.CancelButton = this.closeButton;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label instructionsLabel;
        private System.Windows.Forms.Button closeButton;
    }
}
