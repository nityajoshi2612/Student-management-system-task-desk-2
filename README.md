# Student Management CRUD Console Application

## Overview
A C# console application that manages student records using an in-memory `List<Student>`.

## Features
- Create, read, update, and delete student records.
- Student fields: ID, name, age, and course.
- Prevents duplicate IDs.
- Validates positive numeric values and required text.
- Handles unexpected errors.
- Writes create, update, delete, and application events to `student-management.log`.

## Requirements
- .NET 8 SDK or later
- Visual Studio, Visual Studio Code, or a terminal

## Run
1. Extract the ZIP folder.
2. Open a terminal in the `StudentManagementCRUD` folder.
3. Run `dotnet restore`.
4. Run `dotnet run`.

## Notes
Records are stored in memory and are cleared when the application closes. The log file is created beside the application output when logging is used.
