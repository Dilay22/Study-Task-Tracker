#nullable disable
using System.Windows.Forms;

namespace StudyTaskTracker
{
    partial class TaskListForm
    {
        private void InitializeComponent()
        {
            this._search = new System.Windows.Forms.TextBox();
            this.statusLabel = new System.Windows.Forms.Label();
            this._status = new System.Windows.Forms.ComboBox();
            this.sortLabel = new System.Windows.Forms.Label();
            this._sort = new System.Windows.Forms.ComboBox();
            this._count = new System.Windows.Forms.Label();
            this._grid = new System.Windows.Forms.DataGridView();
            this.addButton = new System.Windows.Forms.Button();
            this.editButton = new System.Windows.Forms.Button();
            this.deleteButton = new System.Windows.Forms.Button();
            this.doneButton = new System.Windows.Forms.Button();
            this.refreshButton = new System.Windows.Forms.Button();
            this.exportButton = new System.Windows.Forms.Button();
            this.summaryButton = new System.Windows.Forms.Button();
            this.helpButton = new System.Windows.Forms.Button();
            this.titleColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.courseColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dueDateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this.SuspendLayout();

            this.titleColumn.HeaderText = "Title";
            this.titleColumn.Name = "titleColumn";
            this.titleColumn.ReadOnly = true;
            this.titleColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            this.courseColumn.HeaderText = "Course";
            this.courseColumn.Name = "courseColumn";
            this.courseColumn.ReadOnly = true;
            this.courseColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            this.dueDateColumn.HeaderText = "Due date";
            this.dueDateColumn.Name = "dueDateColumn";
            this.dueDateColumn.ReadOnly = true;
            this.dueDateColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            this.statusColumn.HeaderText = "Status";
            this.statusColumn.Name = "statusColumn";
            this.statusColumn.ReadOnly = true;
            this.statusColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            this._search.Location = new System.Drawing.Point(12, 14);
            this._search.Name = "_search";
            this._search.Size = new System.Drawing.Size(202, 23);
            this._search.PlaceholderText = "Search title or course";
            this._search.TextChanged += new System.EventHandler(this.Filters_Changed);
            this._search.TabIndex = 0;

            this.statusLabel.Location = new System.Drawing.Point(229, 18);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(40, 15);
            this.statusLabel.Text = "Status";
            this.statusLabel.AutoSize = true;
            this.statusLabel.TabIndex = 1;

            this._status.Location = new System.Drawing.Point(274, 14);
            this._status.Name = "_status";
            this._status.Size = new System.Drawing.Size(110, 23);
            this._status.DropDownStyle = ComboBoxStyle.DropDownList;
            this._status.Items.AddRange(new object[] { "All", "Pending", "Completed" });
            this._status.SelectedIndexChanged += new System.EventHandler(this.Filters_Changed);
            this._status.TabIndex = 2;

            this.sortLabel.Location = new System.Drawing.Point(398, 18);
            this.sortLabel.Name = "sortLabel";
            this.sortLabel.Size = new System.Drawing.Size(35, 15);
            this.sortLabel.Text = "Sort";
            this.sortLabel.AutoSize = true;
            this.sortLabel.TabIndex = 3;

            this._sort.Location = new System.Drawing.Point(433, 14);
            this._sort.Name = "_sort";
            this._sort.Size = new System.Drawing.Size(145, 23);
            this._sort.DropDownStyle = ComboBoxStyle.DropDownList;
            this._sort.Items.AddRange(new object[] { "Due date (earliest)", "Due date (latest)", "Title (A–Z)" });
            this._sort.SelectedIndexChanged += new System.EventHandler(this.Filters_Changed);
            this._sort.TabIndex = 4;

            this._count.Location = new System.Drawing.Point(590, 18);
            this._count.Name = "_count";
            this._count.Size = new System.Drawing.Size(100, 15);
            this._count.Text = "Showing 0 of 0";
            this._count.AutoSize = true;
            this._count.TabIndex = 5;

            this._grid.Location = new System.Drawing.Point(12, 49);
            this._grid.Name = "_grid";
            this._grid.Size = new System.Drawing.Size(826, 371);
            this._grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this._grid.AllowUserToAddRows = false;
            this._grid.AllowUserToDeleteRows = false;
            this._grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this._grid.BackgroundColor = System.Drawing.SystemColors.Window;
            this._grid.ReadOnly = true;
            this._grid.RowHeadersVisible = false;
            this._grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this._grid.MultiSelect = false;
            this._grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.titleColumn, this.courseColumn, this.dueDateColumn, this.statusColumn });
            this._grid.TabIndex = 6;

            this.addButton.Location = new System.Drawing.Point(12, 431);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(81, 28);
            this.addButton.Text = "Add";
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.addButton.Click += new System.EventHandler(this.Add_Click);
            this.addButton.TabIndex = 7;

            this.editButton.Location = new System.Drawing.Point(99, 431);
            this.editButton.Name = "editButton";
            this.editButton.Size = new System.Drawing.Size(81, 28);
            this.editButton.Text = "Edit";
            this.editButton.UseVisualStyleBackColor = true;
            this.editButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.editButton.Click += new System.EventHandler(this.Edit_Click);
            this.editButton.TabIndex = 8;

            this.deleteButton.Location = new System.Drawing.Point(186, 431);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(81, 28);
            this.deleteButton.Text = "Delete";
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.deleteButton.Click += new System.EventHandler(this.Delete_Click);
            this.deleteButton.TabIndex = 9;

            this.doneButton.Location = new System.Drawing.Point(273, 431);
            this.doneButton.Name = "doneButton";
            this.doneButton.Size = new System.Drawing.Size(81, 28);
            this.doneButton.Text = "Mark Done";
            this.doneButton.UseVisualStyleBackColor = true;
            this.doneButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.doneButton.Click += new System.EventHandler(this.MarkDone_Click);
            this.doneButton.TabIndex = 10;

            this.refreshButton.Location = new System.Drawing.Point(360, 431);
            this.refreshButton.Name = "refreshButton";
            this.refreshButton.Size = new System.Drawing.Size(81, 28);
            this.refreshButton.Text = "Refresh";
            this.refreshButton.UseVisualStyleBackColor = true;
            this.refreshButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.refreshButton.Click += new System.EventHandler(this.Refresh_Click);
            this.refreshButton.TabIndex = 11;

            this.exportButton.Location = new System.Drawing.Point(447, 431);
            this.exportButton.Name = "exportButton";
            this.exportButton.Size = new System.Drawing.Size(81, 28);
            this.exportButton.Text = "Export CSV";
            this.exportButton.UseVisualStyleBackColor = true;
            this.exportButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.exportButton.Click += new System.EventHandler(this.Export_Click);
            this.exportButton.TabIndex = 12;

            this.summaryButton.Location = new System.Drawing.Point(534, 431);
            this.summaryButton.Name = "summaryButton";
            this.summaryButton.Size = new System.Drawing.Size(81, 28);
            this.summaryButton.Text = "Summary";
            this.summaryButton.UseVisualStyleBackColor = true;
            this.summaryButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.summaryButton.Click += new System.EventHandler(this.Summary_Click);
            this.summaryButton.TabIndex = 13;

            this.helpButton.Location = new System.Drawing.Point(621, 431);
            this.helpButton.Name = "helpButton";
            this.helpButton.Size = new System.Drawing.Size(81, 28);
            this.helpButton.Text = "Help";
            this.helpButton.UseVisualStyleBackColor = true;
            this.helpButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.helpButton.Click += new System.EventHandler(this.Help_Click);
            this.helpButton.TabIndex = 14;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 470);
            this.Controls.Add(this.helpButton);
            this.Controls.Add(this.summaryButton);
            this.Controls.Add(this.exportButton);
            this.Controls.Add(this.refreshButton);
            this.Controls.Add(this.doneButton);
            this.Controls.Add(this.deleteButton);
            this.Controls.Add(this.editButton);
            this.Controls.Add(this.addButton);
            this.Controls.Add(this._grid);
            this.Controls.Add(this._count);
            this.Controls.Add(this._sort);
            this.Controls.Add(this.sortLabel);
            this.Controls.Add(this._status);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this._search);
            this.Name = "TaskListForm";
            this.Text = "Study Task Tracker";
            this.MinimumSize = new System.Drawing.Size(740, 380);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Shown += new System.EventHandler(this.TaskListForm_Shown);
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox _search;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.ComboBox _status;
        private System.Windows.Forms.Label sortLabel;
        private System.Windows.Forms.ComboBox _sort;
        private System.Windows.Forms.Label _count;
        private System.Windows.Forms.DataGridView _grid;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.Button editButton;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Button doneButton;
        private System.Windows.Forms.Button refreshButton;
        private System.Windows.Forms.Button exportButton;
        private System.Windows.Forms.Button summaryButton;
        private System.Windows.Forms.Button helpButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn titleColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn courseColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dueDateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statusColumn;
    }
}
