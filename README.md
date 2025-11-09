# 🧠 StudyNotes Hub — ASP.NET Core Notes Sharing Platform
A modern, responsive, and secure **ASP.NET Core MVC** web application for **sharing, managing, and browsing academic notes online**.  
Built with a focus on clean UI, strong architecture, and real-world usability.

---

## 🚀 Features

### 👨‍🎓 For Students
- 📤 Upload notes (PDF, DOCX, etc.)
- 📚 Browse and search notes by subject
- 🗂️ Organized view with categories
- 👤 User authentication (Register/Login)

### 🧑‍💼 For Admins
- ✅ Approve or ❌ Reject uploaded notes
- 🧾 View all notes — Approved, Rejected, Pending
- 🗑️ Delete inappropriate or duplicate notes
- 🧭 Centralized management dashboard

---

## 💻 Tech Stack

| Layer | Technology |
|-------|-------------|
| **Frontend** | Bootstrap 5, Razor Views (CSHTML), HTML, CSS |
| **Backend** | ASP.NET Core MVC (.NET 9.0) |
| **Database** | SQL Server LocalDB with Entity Framework Core |
| **Authentication** | ASP.NET Core Identity |
| **Version Control** | Git + GitHub |

---

## 🧩 Project Structure

OnlineNotesPortal/
│
├── OnlineNotesPortal.Core/ # Core models and enums
├── OnlineNotesPortal.Data/ # EF Core DbContext and migrations
├── OnlineNotesPortal.Web/ # MVC application (controllers, views, static files)
│ ├── Controllers/
│ ├── Views/
│ ├── wwwroot/
│ └── Program.cs
│
├── OnlineNotesPortal.sln # Solution file
└── README.md # Project documentation

yaml
Copy code

---

## ⚙️ Setup & Installation

### 1️⃣ Clone the Repository
```bash
git clone https://github.com/yourusername/OnlineNotesPortal.git
cd OnlineNotesPortal
2️⃣ Open in Visual Studio
Open the OnlineNotesPortal.sln file.

Set OnlineNotesPortal.Web as the startup project.

3️⃣ Configure Database Connection (LocalDB)
In appsettings.json (inside the Web project), verify this connection string:

json
Copy code
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=OnlineNotesPortalDB;Trusted_Connection=True;MultipleActiveResultSets=true"
}
🧠 This uses SQL Server LocalDB, which works automatically on Visual Studio.

4️⃣ Apply EF Core Migrations
Open Package Manager Console (PMC) in Visual Studio and run:

powershell
Copy code
Update-Database
This creates all required tables in your LocalDB instance.

5️⃣ Run the Application
Press F5 or run:

bash
Copy code
dotnet run
The site should open at:

arduino
Copy code
https://localhost:portnumber
🔐 Default Admin Credentials
Field	Value
Email	admin@example.com
Password	Admin@123

These are auto-seeded during first database initialization.

🧠 Key Features
Clean, professional UI (Bootstrap 5)
Secure user authentication via Identity
Role-based access (Admin / User)
CRUD operations for notes
Status tracking (Pending / Approved / Rejected)
Centralized Admin Dashboard

🧱 Future Enhancements
🔍 Advanced search and filtering by keywords/tags
🌙 Dark mode toggle
🧠 AI-based note summarization (planned)
📊 Analytics for Admin Dashboard
📱 Mobile-optimized layout
