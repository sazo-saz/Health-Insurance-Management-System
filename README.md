# Health Insurance Claim Management System

A comprehensive, role-based ASP.NET Core MVC application designed to manage health insurance policies, claims, documents, and support tickets.

---

## 🔰 Overview
This system simulates a real-life corporate Health Insurance Claim Management System, much like platforms such as MediBuddy, PolicyBazaar, or employer-provided healthcare portals. It supports core workflows including:

- Policy creation and management
- Claim submission and approval
- Claim adjustment
- Medical document upload and validation
- Admin operations and dashboard
- Role-based support ticketing

The project mimics how organizations manage employee health insurance claims and track medical reimbursements efficiently.

---

## 🏗 Technologies Used
- ASP.NET Core MVC (.NET 9)
- Entity Framework Core
- SQL Server (LocalDB / MSSQL)
- Razor Views
- Bootstrap + Bootswatch Theme
- Session-based Authentication
- Serilog for logging

---

## 🚀 Features
- Role-based authentication using ASP.NET Identity & Sessions
- Policy Management (Create, Edit, Assign, Download)
- Claim Submission & Approval
- Document Upload & Verification
- Support Ticket & Response System
- Admin Dashboards
- PDF Download of Policies


## 🧱 Project Architecture
- N-Layered Architecture (Separation of Concerns)
- Controller Layer
- Service Layer
- Data Access (EF Core)
- View Layer (Razor Views)
- Database: Microsoft SQL Server
App
├── Controllers
├── Services (DI based)
├── Models
├── Views (Razor)
├── wwwroot
└── Data (AppDbContext)

---

## 👥 User Roles and Permissions

| Role            |                                           Capabilities                                                       |
|-----------------|--------------------------------------------------------------------------------------------------------------|
| `POLICYHOLDER`  | Submit claims, upload/delete documents, view status, raise support tickets                                   |
| `AGENT`         | View all claims and policies (read-only), raise support tickets                                              |
| `CLAIM_ADJUSTER`| Adjust claim amounts (only if claim is approved & documents verified), view assigned claims/documents        |
| `ADMIN`         | Full control: manage policies, assign adjusters, resolve support tickets, edit document status, manage users |

---

## 🧠 Real-Life Application

In corporate settings, employees often have health coverage provided by the company. When a medical event occurs:
1. The employee (Policyholder) submits a claim.
2. Uploads required medical documents.
3. The Admin approves the claim after verifying.
4. Claim Adjuster assigns adjusted amount based on the documents.
5. The employee is reimbursed.

This app simulates the full lifecycle and can be extended with payroll APIs, notification systems, and analytics.

---

## 🧪 Modules Implemented
- ✅ User Authentication (Session + Role-based)
- ✅ Policy Management (CRUD)
- ✅ Claim Submission & Approval
- ✅ Document Upload & Verification
- ✅ Admin Document Dashboard with Inline Status Edit
- ✅ Support Ticket Module
- ✅ Responsive Bootstrap UI
- ✅ Bootswatch Theme Integration

---

## 🛠 Setup Instructions for Developers

### 1. Clone the Repository
```bash
git clone https://github.com/yourusername/Health_Insurance_Claim_Management_System.git
```

### 2. Open in Visual Studio 2022
- Launch Visual Studio 2022 (Community Edition)
- Open the solution `.sln` file

### 3. Install Required Packages (if not auto-restored)
```
Install-Package Microsoft.EntityFrameworkCore.SqlServer
Install-Package Microsoft.EntityFrameworkCore.Tools
Install-Package Serilog.AspNetCore
```

### 4. Update Connection String
In `appsettings.json`, adjust:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=HealthInsuranceDB;Trusted_Connection=True;"
}
```

### 5. Database Migration
In the Package Manager Console:
```powershell
Add-Migration InitialCreate
Update-Database
```

Or use:
```
dotnet ef database update
```

### 6. Seed Data
Ensure that `DbInitializer.cs` is called in `Program.cs` during app startup. It seeds:
- Admin, Agent, Claim Adjuster, and Policyholder users
- Sample policies

### 7. Run the Application
Press `F5` or `Ctrl + F5` in Visual Studio. Navigate to `http://localhost:xxxx` to begin.

---

## 🔐 Default Credentials

| Role            | Email                     | Password   |
|-----------------|---------------------------|------------|
| `ADMIN`         | admin@healthcare.com      | Admin@123  |
| `AGENT`         | agent1@healthcare.com     | Agent@123  |
| `CLAIM_ADJUSTER`| adjuster@healthcare.com   | Adjust@123 |
| `POLICYHOLDER`  | user1@healthcare.com      | User@123   |

---

## 💡 Design Patterns & SOLID Principles
- ✅ Dependency Injection (Services via constructor injection)
- ✅ Single Responsibility Principle (Each service has one job)
- ✅ Repository Pattern-like EF usage
- ✅ Separation of Concerns (Controllers vs Services vs Models)

## 🐞 Logging & Error Handling
- Serilog is configured in Program.cs
- All major actions are logged to /logs/app.log
- Error messages use TempData and ViewBag for display

## 🧪 Testing
- Uses NUnit for Unit Testing
- Mocked services using Moq
- Separate *.UnitTests project for test coverage of services

---

## 📌 Final Notes
- Adjust `DbInitializer.cs` to modify or expand seed data.
- For future enhancements: notifications, PDF generation, audit logs, payment gateway.
- All modules follow clean MVC and service-based architecture.

---

## 🖼️ Screenshots

Below are key UI pages of the project:

<table>
  <tr>
    <td align="center"><img src="Screenshot (34).png" width="300"/><br/>Login Page</td>
    <td align="center"><img src="Screenshot (35).png" width="300"/><br/>Dashboard</td>
    <td align="center"><img src="Screenshot (36).png" width="300"/><br/>Policy Management</td>
  </tr>
  <tr>
    <td align="center"><img src="Screenshot (37).png" width="300"/><br/>Claim Submission</td>
    <td align="center"><img src="Screenshot (38).png" width="300"/><br/>Document Upload</td>
    <td align="center"><img src="Screenshot (39).png" width="300"/><br/>Support Ticket</td>
  </tr>

   <tr>
    <td align="center"><img src="Screenshot (40).png" width="300"/><br/>Claim Submission</td>
    <td align="center"><img src="Screenshot (41).png" width="300"/><br/>Document Upload</td>
    <td align="center"><img src="Screenshot (42).png" width="300"/><br/>Support Ticket</td>
  </tr>

   <tr>
    <td align="center"><img src="Screenshot (43).png" width="300"/><br/>Claim Submission</td>
    <td align="center"><img src="Screenshot (44).png" width="300"/><br/>Document Upload</td>
    <td align="center"><img src="Screenshot (45).png" width="300"/><br/>Support Ticket</td>
  </tr>

   <tr>
    <td align="center"><img src="Screenshot (46).png" width="300"/><br/>Claim Submission</td>
    <td align="center"><img src="Screenshot (47).png" width="300"/><br/>Document Upload</td>
    <td align="center"><img src="Screenshot (48).png" width="300"/><br/>Support Ticket</td>
  </tr>

   <tr>
    <td align="center"><img src="Screenshot (49).png" width="300"/><br/>Claim Submission</td>
    <td align="center"><img src="Screenshot (50).png" width="300"/><br/>Document Upload</td>
    <td align="center"><img src="Screenshot (51).png" width="300"/><br/>Support Ticket</td>
  </tr>
</table>



---

## 🤝 Contribution
Pull requests are welcome! For major changes, please open an issue first to discuss what you would like to change.

---

## 📄 License
This project is licensed for educational and demonstration purposes only.
