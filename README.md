# GitHub Cloud Connector (ASP.NET Core)

## 📌 Overview

This project is a backend API built using ASP.NET Core that integrates with GitHub REST APIs.

It demonstrates:

* External API integration
* Secure authentication using Personal Access Token (PAT)
* Clean architecture (Controller + Service)
* Error handling and validation

---

## 🚀 Tech Stack

* .NET 8 (ASP.NET Core Web API)
* C#
* HttpClient
* Newtonsoft.Json
* Swagger (OpenAPI)

---

## 🔐 Authentication

Uses GitHub Personal Access Token (PAT).

Configure in `appsettings.json`:

```json
"GitHub": {
  "BaseUrl": "https://api.github.com/",
  "TokenName": "YOUR_TOKEN_ENVIRONMENT_VARIABLE_NAME"
}
```

Add the environment variable with the name mentioned in appsettings TokenName. We will read the token from that environment variable.
---

## ▶️ How to Run

1. Clone the repository
2. Open in Visual Studio 2022
3. Add your GitHub PAT in `appsettings.json`
4. Run the project

Swagger will open:

```
https://localhost:xxxx/swagger
```

---

## 📡 API Endpoints

### 🔹 Get Repositories

```
GET /api/github/repos?username=octocat
```

---

### 🔹 Create Issue

```
POST /api/github/create-issue
```

Request Body:

```json
{
  "owner": "your-username",
  "repo": "your-repo",
  "title": "Test Issue",
  "body": "Created via API"
}
```

---

## ⚠️ Error Handling

* Returns structured error responses
* Handles GitHub API failures
* Validates input using Data Annotations

---

## 📂 Project Structure

```
Controllers/     → API endpoints
Services/        → Business logic (GitHub API calls)
Models/          → Request/Response models
Configurations/  → App settings
```

---

## ⭐ Features

* Fetch GitHub repositories
* Create GitHub issues
* Clean and modular code
* Production-ready structure

---

## 📌 Notes

* Do NOT commit your PAT token to GitHub
* Use environment variables or user secrets in real-world apps
