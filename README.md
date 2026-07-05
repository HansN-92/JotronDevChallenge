# Jotron Certificate Manager

A web-based certificate management system developed as part of the Jotron Developer Challenge. The application allows users to upload, store, view, search, and download maritime certificates in a structured database.

---

## Technology Stack

![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-512BD4?style=flat&logo=dotnet&logoColor=white)
![Entity Framework](https://img.shields.io/badge/Entity_Framework-512BD4?style=flat&logo=dotnet&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-003B57?style=flat&logo=sqlite&logoColor=white)
![HTML](https://img.shields.io/badge/HTML5-E34F26?style=flat&logo=html5&logoColor=white)
![CSS](https://img.shields.io/badge/CSS3-1572B6?style=flat&logo=css3&logoColor=white)
![JavaScript](https://img.shields.io/badge/JavaScript-F7DF1E?style=flat&logo=javascript&logoColor=black)

| Layer | Technology | Why |
|---|---|---|
| Backend | ASP.NET Core Web API (C#) | REST API, business logic, file handling |
| Database | SQLite + Entity Framework Core | Lightweight, no setup required, EF handles SQL automatically |
| Frontend | HTML + CSS + JavaScript | Simple, no framework dependencies, fetch() for API communication |
| File Storage | Local filesystem (wwwroot/uploads) | Simple local storage; Azure Blob Storage in production |

---

## Project Structure

```
JotronDevChallenge/
├── Controllers/
│   └── CertificatesController.cs   # API endpoints (GET, POST, download)
├── Data/
│   └── AppDbContext.cs              # Entity Framework database context
├── Models/
│   └── Certificate.cs              # Certificate data model
├── wwwroot/
│   ├── index.html                  # Main frontend page
│   ├── style.css                   # Styling
│   ├── app.js                      # Frontend logic and API calls
│   └── uploads/                    # Uploaded certificate files (auto-created)
├── Program.cs                      # App configuration and startup
└── certificates.db                 # SQLite database (auto-created on first run)
```

---

## Features

- Upload certificates with metadata (type, number, notified body, issue date, expiry date)
- Supports PDF, JPG, PNG and DOCX file formats
- View all certificates in a table
- Search certificates by certificate number
- Filter certificates by type
- Download stored certificate files
- Visual warning for expired certificates

---

## How to Run

### Requirements
- [Visual Studio 2022](https://visualstudio.microsoft.com/) with **ASP.NET and web development** workload
- [.NET 10 SDK](https://dotnet.microsoft.com/)

### Steps

1. Clone the repository
```bash
git clone https://github.com/HansN-92/JotronDevChallenge.git
cd JotronDevChallenge
```

2. Open `JotronDevChallenge.sln` in Visual Studio

3. Press **F5** or click the green play button to run

4. The browser will open automatically at `https://localhost:7087`

> The SQLite database and uploads folder are created automatically on first run. No setup required.

---

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/certificates` | Get all certificates (supports `?search=` and `?type=` query params) |
| POST | `/api/certificates` | Upload a new certificate with file |
| GET | `/api/certificates/download/{id}` | Download a certificate file by ID |

### Example: Get all Type Approval certificates
```
GET /api/certificates?type=typeapproval
```

### Example: Search by certificate number
```
GET /api/certificates?search=CERT-2024-001
```

---

## Certificate Types

| Value | Label |
|---|---|
| `declaration` | Declaration of Conformity |
| `greenpassport` | Green Passport |
| `typeapproval` | Type Approval |
| `productcert` | Product Certificate |

---

## Assumptions Made

- **No authentication** — the system assumes a trusted internal environment. In production, Azure AD or JWT-based authentication would be added.
- **Local file storage** — uploaded files are stored on the local filesystem. In a cloud deployment, Azure Blob Storage would be the appropriate solution.
- **SQLite database** — chosen for simplicity and zero-configuration setup. A production system would use SQL Server or Azure SQL.
- **Single user** — no multi-user or role-based access control is implemented.
- **No file size limit** — a maximum file size should be enforced in a production environment.

---

## What I Would Add in Production

- Azure AD authentication
- Azure Blob Storage for file storage
- Azure SQL or SQL Server instead of SQLite
- File size validation and virus scanning
- Email notifications for expiring certificates
- Edit and delete certificate functionality
- Pagination for large datasets
- Unit tests for API endpoints

---

## Author

Hans N — [GitHub: HansN-92](https://github.com/HansN-92)

Developed as part of the Jotron Developer Challenge.
