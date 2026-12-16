# Study Task Tracker

Keep assignments, deadlines, and progress in one place.

Study Task Tracker is a desktop application that helps students organize coursework across different subjects. Tasks are saved locally, so the list is available when the application is reopened.

## Features

- **Manage assignments** — add, view, edit, and delete tasks with a title, course, and due date.
- **Track progress** — mark tasks as completed or reopen them through the editor.
- **Find tasks** — search by title or course and filter by Pending or Completed status.
- **Prioritize work** — sort by earliest due date, latest due date, or title.
- **Review totals** — see total, pending, and completed task counts in Summary.
- **Export records** — save the displayed list to CSV, including its search, filter, and sort order.
- **Save locally** — retain task records in a SQLite database between sessions.

The app includes input validation, delete confirmation, error messages, and a Help/About window.

## Built With

- C# and .NET 8 — Application logic
- Windows Forms — Desktop interface and event handling
- SQLite — Local task storage
- Microsoft.Data.Sqlite — Database connections and SQL commands

## Getting Started

### Requirements

- Windows
- Visual Studio 2022 with the **.NET desktop development** workload and .NET 8 SDK
- Internet access for the initial NuGet package restore

### Run the Project

1. Clone this repository or download and extract its ZIP.
2. In Visual Studio, choose **Open a project or solution** and select **StudyTaskTracker.sln**.
3. Build the solution and press **F5**.

The application creates its database automatically on first launch.

## Using the App

1. Click **Add**, enter the task title and course, select a due date, and save.
2. Select a row to **Edit**, **Delete**, or **Mark Done**.
3. Use the search box and dropdowns to find and organize tasks.
4. Open **Summary** to review all task counts, or **Export CSV** to save the displayed rows.

## Database

Tasks are stored in the current Windows account's local application data folder.

%LOCALAPPDATA%\StudyTaskTracker\tasks.db

The `Tasks` table stores `Id`, `Title`, `Course`, `DueDate`, and `IsDone`. A status of `0` means pending, and `1` means completed. The repository uses parameterized SQL for reading and changing records.

## Project Structure

- `Program.cs` — Starts the application
- `StudyTask.cs` — Represents one task
- `TaskRepository.cs` — Creates the database table and handles SQL operations
- `TaskListForm.cs` — Displays tasks and handles search, filters, sorting, and actions
- `TaskEditorForm.cs` — Collects and validates task details
- `SummaryForm.cs` — Displays task counts
- `HelpForm.cs` — Explains how to use the app
- `*.Designer.cs` — Defines the editable form layouts
- `docs/` — Contains the project overview, user guide, and code explanation

## Authors

**Dilay Selim and Eda Selmani**

Visual Programming course project, International Balkan University.
