#nullable disable
using System.Windows.Forms;

namespace StudyTaskTracker
{
    partial class SummaryForm
    {
        private void InitializeComponent()
        {
            this.totalLabel = new System.Windows.Forms.Label();
            this.pendingLabel = new System.Windows.Forms.Label();
            this.completedLabel = new System.Windows.Forms.Label();
            this.closeButton = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.totalLabel.Location = new System.Drawing.Point(16, 16);
            this.totalLabel.Name = "totalLabel";
            this.totalLabel.Size = new System.Drawing.Size(365, 18);
            this.totalLabel.Text = "Total tasks: 0";
            this.totalLabel.AutoSize = true;
            this.totalLabel.MaximumSize = new System.Drawing.Size(365, 0);
            this.totalLabel.TabIndex = 0;

            this.pendingLabel.Location = new System.Drawing.Point(16, 46);
            this.pendingLabel.Name = "pendingLabel";
            this.pendingLabel.Size = new System.Drawing.Size(365, 18);
            this.pendingLabel.Text = "Pending: 0";
            this.pendingLabel.AutoSize = true;
            this.pendingLabel.MaximumSize = new System.Drawing.Size(365, 0);
            this.pendingLabel.TabIndex = 1;

            this.completedLabel.Location = new System.Drawing.Point(16, 76);
            this.completedLabel.Name = "completedLabel";
            this.completedLabel.Size = new System.Drawing.Size(365, 18);
            this.completedLabel.Text = "Completed: 0";
            this.completedLabel.AutoSize = true;
            this.completedLabel.MaximumSize = new System.Drawing.Size(365, 0);
            this.completedLabel.TabIndex = 2;

            this.closeButton.Location = new System.Drawing.Point(16, 120);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(78, 28);
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.closeButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.closeButton.TabIndex = 3;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(300, 180);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.completedLabel);
            this.Controls.Add(this.pendingLabel);
            this.Controls.Add(this.totalLabel);
            this.Name = "SummaryForm";
            this.Text = "Task Summary";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.AcceptButton = this.closeButton;
            this.CancelButton = this.closeButton;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label totalLabel;
        private System.Windows.Forms.Label pendingLabel;
        private System.Windows.Forms.Label completedLabel;
        private System.Windows.Forms.Button closeButton;
    }
}
