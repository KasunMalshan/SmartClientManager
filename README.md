# Smart Client Manager (Client Registration System – CRS)

A standalone **C# / .NET 8 Windows Forms** desktop application built with Object-Oriented Programming (OOP) principles for an SME to register, manage, search, print, and persist client records in **MySQL** as well as **AES-256 encrypted CSV and JSON** files.

---

## Key Features & Assignment Task Mapping

| Task | Requirement | Implementation |
| --- | --- | --- |
| **Task 1** | Client registration, unique ID generation/validation, 5 product categories (`Software`, `Laptops & PC`, `Games`, `Office Tools`, `Accessories`), update existing clients | `Models/Client.cs`, `Models/ProductCategory.cs`, `Helpers/ValidationHelper.cs`, `Services/MySqlClientService.cs`, `Services/ClientService.cs`, `Forms/ClientForm.cs` |
| **Task 2** | Search by Client ID, Client Name (partial match), Product Category; display in `DataGridView` | `Services/MySqlClientService.cs`, `Services/ClientService.cs`, `Forms/ClientListForm.cs` |
| **Task 3** | Admin-only deletion with confirmation dialog; Staff prevented from deleting | `Services/MySqlClientService.cs`, `Services/ClientService.cs`, `Forms/ClientListForm.cs` |
| **Task 4** | Print all records Ordered by Name or Unordered (original storage order) via `PrintDocument` and `PrintPreviewDialog` | `Services/PrintReportBuilder.cs`, `Services/PrintService.cs`, `Forms/PrintOptionsForm.cs` |
| **Task 5** | User registration & login (`Admin` vs `Staff`) enforced in the service layer | `Models/User.cs`, `Services/AuthenticationServiceBase.cs`, `Services/MySqlAuthenticationService.cs`, `Forms/LoginForm.cs`, `Forms/RegisterUserForm.cs`, `Forms/DashboardForm.cs` |
| **Task 6** | Encrypted CSV and JSON save/load using AES-256 + error handling (no plaintext client data written to disk) | `Services/EncryptionService.cs`, `Services/FileService.cs`, `Helpers/CsvHelper.cs`, `Forms/FileManagementForm.cs` |

---

## OOP Architecture

```text
SmartClientManager.sln
├── SmartClientManager/
│   ├── Program.cs                        # Application entry point & login/logout session loop
│   ├── Models/
│   │   ├── Person.cs                     # Abstract base class (Abstraction, Encapsulation)
│   │   ├── Client.cs                     # Inherits Person; validated client domain model
│   │   ├── User.cs                       # Abstract User : Person with AdminUser & StaffUser (Polymorphism)
│   │   └── ProductCategory.cs            # Enum + display label helpers for the 5 product categories
│   ├── Services/
│   │   ├── IAuthenticationService.cs / AuthenticationService.cs
│   │   ├── IClientService.cs / ClientService.cs
│   │   ├── IEncryptionService.cs / EncryptionService.cs
│   │   ├── IFileService.cs / FileService.cs
│   │   ├── PrintReportBuilder.cs
│   │   └── PrintService.cs
│   ├── Helpers/
│   │   ├── ValidationHelper.cs
│   │   ├── CsvHelper.cs
│   │   └── ThemeHelper.cs
│   ├── Forms/
│   │   ├── LoginForm.cs                  # Screen 1: Login Screen
│   │   ├── DashboardForm.cs              # Screen 2: Main Dashboard & Sidebar Navigation
│   │   ├── ClientForm.cs                 # Screen 3: Client Registration / Edit Screen
│   │   ├── ClientListForm.cs             # Screens 4 & 5: Client Management & Search Results
│   │   ├── FileManagementForm.cs         # Screen 6: Encrypted CSV/JSON Import & Export
│   │   └── PrintOptionsForm.cs           # Screen 7: Print Ordering & PrintPreviewDialog Launcher
│   └── Data/                             # Default folder for encrypted .csv.enc / .json.enc files
└── SmartClientManager.Tests/             # xUnit automated test suite
```

### Encryption Design (AES-256)
- Client data is serialized to **CSV** or **JSON** strictly in memory (`MemoryStream` / `StringBuilder`).
- `EncryptionService` derives a 256-bit AES key and a 256-bit HMAC-SHA256 key from the user's password + a fresh random 16-byte salt via **PBKDF2-SHA256** (`100,000` iterations).
- Data is encrypted using **AES-256-CBC (PKCS7)** with a fresh random 16-byte IV, authenticated with an Encrypt-then-MAC **HMAC-SHA256** tag, and prefixed with the `SCM1` magic header.
- Wrong passwords, tampered bytes, invalid headers, or missing files throw specific exceptions caught and surfaced as clear user-friendly messages.

---

## Default Login Credentials (Demo Accounts)

Passwords are stored in memory using salted PBKDF2-SHA256 hashes (no plaintext passwords stored in `User` objects):

| Role | Username | Password | Permissions |
| --- | --- | --- | --- |
| **Admin** | `admin` | `Admin@123` | Add, Update, Search, Delete, Print, Save & Load encrypted CSV/JSON |
| **Staff** | `staff` | `Staff@123` | Add clients, Search clients, Print records |

---

## MySQL Database Setup

The application connects to **MySQL** via `MySqlConnector` and automatically creates the `smart_client_manager` database, `users` table, `clients` table, and default demo accounts on first launch. You can also run `SmartClientManager/Data/schema.sql` manually in MySQL Workbench or phpMyAdmin.

1. Start **MySQL** (e.g., via **XAMPP Control Panel → Start MySQL** or **MySQL Server**).
2. Check `SmartClientManager/appsettings.json`:
   ```json
   {
     "Database": {
       "UseMySql": true,
       "ConnectionString": "Server=localhost;Port=3306;Database=smart_client_manager;User ID=root;Password=;"
     }
   }
   ```
   - For **XAMPP**, default `User ID=root` and empty `Password=` works out of the box.
   - For **MySQL Server**, replace `Password=` with your MySQL root/user password.
   - To run without MySQL, set `"UseMySql": false` (or choose **No** on the startup connection dialog to use offline in-memory fallback).

---

## How to Open, Build, and Run

### Prerequisites
- **.NET 8.0 SDK** (`winget install Microsoft.DotNet.SDK.8`) or **Visual Studio 2022** with the **.NET desktop development** workload.
- **MySQL / MariaDB** (e.g., XAMPP or MySQL Community Server).

### Run from Terminal
```powershell
dotnet restore SmartClientManager.sln
dotnet build SmartClientManager.sln
dotnet run --project SmartClientManager\SmartClientManager.csproj
```

### Run Unit Tests
```powershell
dotnet test SmartClientManager.Tests\SmartClientManager.Tests.csproj
```

---

## Screenshots Checklist (For Final Submission)
Capture screenshots in `docs/screenshots/` after running the application in Visual Studio 2022:
1. Login Screen (`LoginForm`)
2. Main Dashboard as Admin (`DashboardForm`)
3. Client Registration Screen (`ClientForm`)
4. Client Management Screen (`ClientListForm`)
5. Search Results Screen (partial name / category search)
6. File Import/Export Screen (`FileManagementForm`)
7. Print Preview Screen (`PrintPreviewDialog` via `PrintOptionsForm`)
8. Staff Restricted View (Delete / Update / File Export disabled & service error handling)
