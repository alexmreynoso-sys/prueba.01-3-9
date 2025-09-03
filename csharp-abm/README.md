# C# Student Management System

A simple C# Console Application for managing students in a didactic game. This is Sprint 1 implementation with basic CRUD operations.

## Features

- Create new students with auto-incrementing IDs
- View all registered students
- Update existing student information
- Delete students with confirmation
- Input validation for names and ages
- Sample data included for testing

## Requirements

- .NET 8.0 SDK or later

## Setup and Running

1. Navigate to the project directory:
```bash
cd csharp-abm
```

2. Restore dependencies (if needed):
```bash
dotnet restore
```

3. Run the application:
```bash
dotnet run
```

## Usage

The application starts with a menu system:

```
=== MENU ===
1. Register new student
2. View student list
3. Update student
4. Delete student
5. Exit
```

### Menu Options

1. **Register new student**: Add a new student with name and age
2. **View student list**: Display all registered students
3. **Update student**: Modify existing student information by ID
4. **Delete student**: Remove a student by ID (with confirmation)
5. **Exit**: Close the application

## Sample Data

The application includes 3 sample students for testing:
- Emma Wilson (ID: 1, Age: 8)
- Liam Johnson (ID: 2, Age: 9)
- Sophia Brown (ID: 3, Age: 7)

## Input Validation

- **Name**: Cannot be empty or whitespace
- **Age**: Must be a valid integer between 1 and 120
- **ID**: Must be a valid integer that exists in the system

## Project Structure

```
csharp-abm/
├── StudentManagement.csproj    # Project file
├── Program.cs                  # Main application logic
├── Student.cs                  # Student model class
└── README.md                   # This file
```

## Compilation

To compile without running:
```bash
dotnet build
```

To create a release build:
```bash
dotnet build --configuration Release
```

## Next Steps (Future Sprints)

- Connect to a database (SQL Server, SQLite, etc.)
- Add more student fields (grade, subjects, etc.)
- Implement data persistence
- Add search and filtering functionality
- Create a GUI version (WinForms/WPF)
- Add data export/import features