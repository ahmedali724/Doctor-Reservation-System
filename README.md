# 🏥 Doctor Appointment Reservation System

A full-stack Healthcare Appointment Reservation System built with ASP.NET Core MVC, inspired by platforms like Vezeeta.

---

## 📌 Project Overview

This system allows patients to search for doctors, book appointments, and manage their reservations online.
Doctors can manage schedules and appointments, while admins control the entire system.

---

## 🚀 Features

### 👤 Patient

* Register & Login
* Search for doctors
* Filter by specialization, location, price, and rating
* Book appointments
* Cancel / Reschedule appointments
* View booking history
* Add reviews & ratings

---

### 🩺 Doctor

* Manage profile
* Set availability schedule
* Accept / Reject appointments
* View patient bookings
* Manage clinic info

---

### 🛠️ Admin

* Manage users
* Approve doctors
* Manage specializations
* View reports & statistics
* Moderate reviews

---

## 🏗️ Architecture

The project follows a **3-Layer Architecture**:

* Presentation Layer (MVC)
* Business Layer (Services)
* Data Access Layer (Repositories + EF Core)

---

## 🛠️ Technologies Used

### Backend

* ASP.NET Core MVC
* Entity Framework Core
* SQL Server
* ASP.NET Identity

### Frontend

* HTML
* CSS
* Bootstrap
* JavaScript

---

## 🗄️ Database Design

### Main Entities

* Users
* Doctors
* Patients
* Appointments
* Specializations
* Reviews
* Notifications

---

## 🔐 Authentication & Authorization

* ASP.NET Identity
* Role-based access:

  * Admin
  * Doctor
  * Patient

---

## 📅 Appointment System

* Real-time booking
* Prevent double booking
* Appointment status:

  * Pending
  * Confirmed
  * Completed
  * Cancelled
  * Rejected

---

## 📁 Project Structure

```
/Controllers
/Models
/ViewModels
/Services
/Repositories
/Data
/wwwroot
```

---

## ⚙️ Setup Instructions

1. Clone the repository:

```
git clone <repo-link>
```

2. Navigate to project:

```
cd Doctor-Reservation-System
```

3. Update connection string in `appsettings.json`

4. Run migrations:

```
Add-Migration Init
Update-Database
```

5. Run the project:

```
dotnet run
```

---

## 🔄 Git Workflow

* main → production
* develop → integration
* feature/* → development branches

---

## 👥 Team Workflow

* Each developer works on a separate feature branch
* Pull Requests required before merging
* Code review mandatory

---

## 📌 Future Enhancements

* Online payments
* Video consultation
* AI doctor recommendation
* Mobile application
* Multi-language support

---

## 📄 License

This project is for educational purposes.

---

## 👨‍💻 Author

Developed by the team as part of a full-stack ASP.NET MVC project.
