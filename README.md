# Inventory Management System

## 📌 Project Overview

The **Inventory Management System** is a web-based application developed using **ASP.NET Core MVC and Entity Framework Core** to manage organizational assets and inventory efficiently.

The system provides inventory management, user administration, role-based access control, notifications, audit tracking, dashboards, and reports through a web-based interface.

## 🛠️ Technologies Used

- **Backend:** ASP.NET Core MVC
- **Programming Language:** C#
- **ORM:** Entity Framework Core
- **Database:** SQLite
- **Frontend:** HTML, CSS, Bootstrap 5, JavaScript
- **Authentication:** JWT-based authentication
- **Authorization:** Role-Based Access Control (RBAC) and permission-based authorization
- **Testing:** xUnit
- **Version Control:** Git and GitHub

## 🏗️ Architecture

```text
Browser
   ↓
Razor Views / Bootstrap / JavaScript
   ↓
MVC Controllers
   ↓
Service Layer
   ↓
Entity Framework Core
   ↓
SQLite Database
```

The application follows a layered architecture where controllers handle requests, services contain business logic, and Entity Framework Core handles database operations.

## ✨ Key Features

### 🔐 Authentication & Authorization

- Secure user login and logout
- JWT-based authentication
- Password hashing using PBKDF2
- Password policy validation
- Role-based authorization
- Permission-based authorization
- Access Denied handling
- Deactivated users cannot log in

### 👥 User Management

- Create users
- Edit user details
- Activate and deactivate users
- Assign roles to users
- Manage user access

### 🛡️ Role & Permission Management

The system supports two main roles:

- **Asset Manager**
- **Inventory Executive**

The permission system includes:

- `VIEW_ASSET`
- `CREATE_ASSET`
- `EDIT_ASSET`
- `DELETE_ASSET`
- `VIEW_REPORT`
- `MANAGE_USERS`
- `MANAGE_ROLES`
- `MANAGE_PERMISSIONS`
- `MANAGE_ORGANIZATION`
- `VIEW_NOTIFICATIONS`

Permissions are associated with roles and are used to control access to different modules.

### 📦 Inventory Management

- Add inventory assets
- Edit asset information
- Delete assets
- Search and filter assets
- Manage asset categories
- Track asset status
- Assign assets to users

Supported asset statuses include:

- Available
- Assigned
- Maintenance
- Damaged
- Retired
- Lost

### 🔔 Notifications

- In-app notifications
- Read/unread notification management
- Notification count
- Email notification support
- Notifications for asset creation, update, and deletion

### 📊 Dashboard

The dashboard provides information such as:

- Total assets
- Available assets
- Assigned assets
- Maintenance assets
- Retired assets
- Category statistics
- Status statistics
- Location statistics
- Department statistics
- Recent assets
- Unread notifications

### 📑 Reports

The system provides HTML-based reports for:

- Inventory Register
- Asset Status
- Category
- Location
- Department/User
- Inventory Activity

Reports include organisation information, generated date, filters, and total records.

### 📝 Audit Trail

The application records important inventory activities such as:

- Asset creation
- Asset updates
- Asset deletion

## 👩‍💻 My Contribution — Member 6

This was developed as part of a **9-member team project**.

My assigned responsibility was **User Administration and Role-Based Access Control (RBAC)**.

### Responsibilities

- Developed user management functionality
- Implemented user creation and editing
- Implemented user activation and deactivation
- Implemented role assignment
- Developed role management
- Implemented permission management
- Implemented role-permission mapping
- Worked on permission-based access control
- Developed Users and Roles management interfaces
- Integrated user administration with the application's authorization system

### Main Areas

```text
User Administration
        ↓
Role Management
        ↓
Permission Management
        ↓
Role-Permission Mapping
        ↓
RBAC Authorization
```

## 🧪 Testing

The project includes xUnit tests covering areas such as:

- Password hashing
- Password policy validation
- Login validation
- Invalid credentials
- Deactivated user login
- Asset creation
- Duplicate asset code validation
- Asset assignment validation

Run the tests using:

```bash
dotnet test
```

## 🚀 How to Run

### Prerequisites

- .NET SDK
- Visual Studio Code or Visual Studio
- Git

### Clone the repository

```bash
git clone https://github.com/RamyaReddi55/Inventory-Management-System.git
```

### Navigate to the application

```bash
cd AssetSphere
```

### Restore dependencies

```bash
dotnet restore
```

### Build the project

```bash
dotnet build
```

### Run the application

```bash
dotnet run
```

Open the URL displayed in the terminal in your browser.

## ⚙️ Configuration

Before using the application beyond a local/demo environment:

- Configure the JWT secret securely.
- Configure SMTP settings if email notifications are required.
- Use environment variables or .NET User Secrets for sensitive configuration.
- Configure an appropriate persistent database for production use.

## 👥 Team Project

This application was developed as a **9-member team project**, with different members responsible for architecture, database/domain, authentication, inventory, master data, user administration/RBAC, dashboard, notifications/audit, and reports/UI.

## 📄 Project Status

The project provides an integrated inventory management solution with authentication, RBAC, inventory management, notifications, auditing, dashboards, and reporting features.

---

### Author

**Ramya Reddi**

GitHub: [RamyaReddi55](https://github.com/RamyaReddi55)
