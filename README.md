# Library Management System (.NET & Entity Framework)

A comprehensive desktop application for managing library operations, including book tracking, member records, and borrowing processes. Built with a clean architecture and moden .NET patterns.

## 🚀 Technologies
- **Language**: C#
- **Framework**: .NET (WinForms)
- **Data Access**: Entity Framework Core
- **Database**: SQL Server / LocalDB
- **Architecture**: Layered Architecture (UI, Application, Domain, Infrastructure)

## ✨ Key Features
- **Member Management**: Track member details and borrowing history.
- **Book Catalog**: Manage books, authors, and categories.
- **Borrowing System**: Handle loans, returns, and due dates.
- **User Authentication**: Secure login and password management.
- **Dashboard**: Quick overview of library statistics.

## 🛠️ Project Structure
- **UI**: WinForms views and UI logic.
- **Application**: Business services and logic.
- **Domain**: Core entities and data types.
- **Infrastructure**: Database context, migrations, and repository implementations.

## 📥 Installation & Setup
1. Clone the repository.
2. Open `FinalAssignment_2123110404_HoSiNguyen.sln` in Visual Studio 2022.
3. Update the connection string in `appsettings.json` or `DbContext` if necessary.
4. Run `Update-Database` in Package Manager Console.
5. Build and run the project.
