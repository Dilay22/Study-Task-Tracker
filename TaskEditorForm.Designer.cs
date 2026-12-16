#nullable disable
using System.Windows.Forms;

namespace StudyTaskTracker
{
    partial class TaskEditorForm
    {
        private void InitializeComponent()
        {
            this.titleLabel = new System.Windows.Forms.Label();
            this.titleTextBox = new System.Windows.Forms.TextBox();
            this.courseLabel = new System.Windows.Forms.Label();
            this.courseTextBox = new System.Windows.Forms.TextBox();
            this.dueDateLabel = new System.Windows.Forms.Label();
            this.dueDatePicker = new System.Windows.Forms.DateTimePicker();
            this.completedCheckBox = new System.Windows.Forms.CheckBox();
            this.saveButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.titleLabel.Location = new System.Drawing.Point(20, 20);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(30, 15);
            this.titleLabel.Text = "Title";
            this.titleLabel.AutoSize = true;
            this.titleLabel.TabIndex = 0;

            this.titleTextBox.Location = new System.Drawing.Point(20, 42);
            this.titleTextBox.Name = "titleTextBox";
            this.titleTextBox.Size = new System.Drawing.Size(334, 23);
            this.titleTextBox.MaxLength = 120;
            this.titleTextBox.TabIndex = 1;

            this.courseLabel.Location = new System.Drawing.Point(20, 82);
            this.courseLabel.Name = "courseLabel";
            this.courseLabel.Size = new System.Drawing.Size(45, 15);
            this.courseLabel.Text = "Course";
            this.courseLabel.AutoSize = true;
            this.courseLabel.TabIndex = 2;

            this.courseTextBox.Location = new System.Drawing.Point(20, 104);
            this.courseTextBox.Name = "courseTextBox";
            this.courseTextBox.Size = new System.Drawing.Size(334, 23);
            this.courseTextBox.MaxLength = 100;
            this.courseTextBox.TabIndex = 3;

            this.dueDateLabel.Location = new System.Drawing.Point(20, 144);
            this.dueDateLabel.Name = "dueDateLabel";
            this.dueDateLabel.Size = new System.Drawing.Size(56, 15);
            this.dueDateLabel.Text = "Due date";
            this.dueDateLabel.AutoSize = true;
            this.dueDateLabel.TabIndex = 4;

            this.dueDatePicker.Location = new System.Drawing.Point(20, 166);
            this.dueDatePicker.Name = "dueDatePicker";
            this.dueDatePicker.Size = new System.Drawing.Size(150, 23);
            this.dueDatePicker.Format = DateTimePickerFormat.Short;
            this.dueDatePicker.TabIndex = 5;

            this.completedCheckBox.Location = new System.Drawing.Point(20, 206);
            this.completedCheckBox.Name = "completedCheckBox";
            this.completedCheckBox.Size = new System.Drawing.Size(90, 24);
            this.completedCheckBox.Text = "Completed";
            this.completedCheckBox.AutoSize = true;
            this.completedCheckBox.TabIndex = 6;

            this.saveButton.Location = new System.Drawing.Point(190, 252);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(78, 30);
            this.saveButton.Text = "Save";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.saveButton.Click += new System.EventHandler(this.Save_Click);
            this.saveButton.TabIndex = 7;

            this.cancelButton.Location = new System.Drawing.Point(276, 252);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(78, 30);
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            this.cancelButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.TabIndex = 8;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(374, 300);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.completedCheckBox);
            this.Controls.Add(this.dueDatePicker);
            this.Controls.Add(this.dueDateLabel);
            this.Controls.Add(this.courseTextBox);
            this.Controls.Add(this.courseLabel);
            this.Controls.Add(this.titleTextBox);
            this.Controls.Add(this.titleLabel);
            this.Name = "TaskEditorForm";
            this.Text = "Add Task";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.AcceptButton = this.saveButton;
            this.CancelButton = this.cancelButton;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.TextBox titleTextBox;
        private System.Windows.Forms.Label courseLabel;
        private System.Windows.Forms.TextBox courseTextBox;
        private System.Windows.Forms.Label dueDateLabel;
        private System.Windows.Forms.DateTimePicker dueDatePicker;
        private System.Windows.Forms.CheckBox completedCheckBox;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button cancelButton;
    }
}
