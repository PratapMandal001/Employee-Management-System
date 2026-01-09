# Employee Management System

## 📌 Project Overview
Employee Management System is a web-based application developed using **ASP.NET Core MVC** that allows organizations to manage employee records efficiently.  
The system supports creating, viewing, updating, and deleting employees along with department-wise organization.

This project follows **MVC architecture** and uses **Entity Framework Core** for database operations.

---

## 🛠️ Technologies Used
- **ASP.NET Core MVC**
- **C#**
- **Entity Framework Core**
- **Razor Views (CSHTML)**
- **HTML, CSS, Bootstrap**
- **SQL Server (LocalDB / SQL Server)**

---

## ✨ Key Features
- Add new employees with validation
- Assign employees to departments
- View employee list in tabular format
- Edit employee details
- Delete employee records
- Department management module
- Responsive and modern UI design
- MVC pattern for clean separation of concerns

---

## 🧱 Project Architecture (MVC)
- **Models** – Employee, Department entities with data annotations
- **Views** – Razor pages for UI (Create, List, Edit)
- **Controllers** – Handle requests and business logic
- **Data** – DbContext and database configuration
- **Migrations** – Database version control using EF Core

---

## 📂 Folder Structure
EmployeeManagement/
│── Controllers/
│ ├── EmployeesController.cs
│ ├── DepartmentsController.cs
│
│── Models/
│ ├── Employee.cs
│ ├── Department.cs
│
│── Views/
│ ├── Employees/
│ │ ├── Index.cshtml
│ │ ├── Create.cshtml
│ │ ├── Edit.cshtml
│ ├── Departments/
│
│── Data/
│ └── ApplicationDbContext.cs
│
│── Migrations/
│── wwwroot/
│── Program.cs
│── appsettings.json
