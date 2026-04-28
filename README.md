# UserManagementApiWithMiddleware

## 📌 Project Overview

UserManagementApiWithMiddleware is an ASP.NET Core Web API developed as part of the Coursera "Backend Development with .NET by Microsoft" course.

This project demonstrates:

- Full CRUD operations (Create, Read, Update, Delete)
- Model validation using DataAnnotations
- Custom middleware implementation
- Logging middleware
- API Key authentication middleware
- RESTful API design principles

---

## 🚀 Technologies Used

- .NET 8
- ASP.NET Core Web API
- C#
- In-Memory Data Storage
- Swagger (OpenAPI)

---

## 📂 Project Structure

UserManagementApiWithMiddleware/

│
├── Controllers/
│   └── UsersController.cs
│
├── Models/
│   └── User.cs
│
├── Data/
│   └── UserRepository.cs
│
├── Middleware/
│   ├── LoggingMiddleware.cs
│   └── ApiKeyMiddleware.cs
│
├── Program.cs
├── appsettings.json
└── UserManagementApiWithMiddleware.csproj

---

## 🔹 Features Implemented

### 1️⃣ CRUD Endpoints

| Method | Endpoint | Description |
|--------|----------|------------|
| GET    | /api/users        | Retrieve all users |
| GET    | /api/users/{id}   | Retrieve user by ID |
| POST   | /api/users        | Create new user |
| PUT    | /api/users/{id}   | Update existing user |
| DELETE | /api/users/{id}   | Delete user |

---

### 2️⃣ Model Validation

Validation is implemented using DataAnnotations:

- Name is required (maximum 50 characters)
- Email must be in valid format
- Age must be between 18 and 100

If invalid data is submitted, the API returns HTTP 400 (Bad Request).

---

### 3️⃣ Middleware Implementation

#### ✅ Logging Middleware
- Logs incoming HTTP requests
- Logs response status codes
- Helps monitor API activity

#### ✅ API Key Authentication Middleware
- Requires header: `X-API-KEY`
- Returns 401 if API key is missing
- Returns 403 if API key is invalid
- Allows access only when valid API key is provided

The API key is stored in `appsettings.json` for better configuration management.

---

## ▶️ How to Run the Project

### Step 1: Restore Dependencies

### Step 2: Build the Project

### Step 3: Run the Application

The application will run on:
https://localhost:5001


Swagger UI will open automatically in your browser.

---

## 🔑 How to Test Authentication

When testing using Swagger or Postman, add this header:

Key: X-API-KEY  
Value: SuperSecretKey123  

Without this header, requests will be blocked by the middleware.

---

## 🤖 Use of GitHub Copilot

GitHub Copilot was used during development to:

- Generate initial CRUD controller structure
- Assist in debugging API logic
- Improve middleware implementation
- Refactor and optimize code

All Copilot-generated suggestions were reviewed, tested, and validated before final implementation.

---

## 📘 Learning Outcomes

Through this project, the following backend concepts were demonstrated:

- Building RESTful APIs with ASP.NET Core
- Implementing custom middleware in the request pipeline
- Using dependency injection
- Applying model validation
- Managing HTTP responses properly
- Structuring a clean backend architecture

---

## 📎 Course Information

Course: Backend Development with .NET  
Platform: Coursera  
Project Type: Web API with Middleware Implementation  

---

## 📦 Submission Notes

This project includes:

✔ CRUD endpoints  
✔ Validation  
✔ Middleware (Logging + API Key Authentication)  
✔ Configuration using appsettings.json  
✔ Clean folder structure  
✔ Proper dependency injection  
