# Dynamic Form Builder

## Project Overview

A configurable Dynamic Form Builder developed using Angular, ASP.NET Core Web API, and Microsoft SQL Server.

The application retrieves form definitions dynamically from the backend, generates Angular Reactive Forms based on field configuration, validates user input on both client and server sides, and stores valid submissions in SQL Server.

## Technology Stack

- Frontend: Angular, TypeScript, HTML, CSS
- Backend: ASP.NET Core Web API (.NET 10), C#
- Database: Microsoft SQL Server
- Data Access: ADO.NET using Microsoft.Data.SqlClient
- API Testing: Swagger
- Architecture: Controller-Service-Repository pattern

## Project Structure

```text
TechMahindraAssessment/
│
├── DynamicFormAPI/
│   ├── Controllers/
│   ├── DTOs/
│   ├── Models/
│   ├── Repositories/
│   ├── Services/
│   ├── Validators/
│   ├── Uploads/
│   ├── appsettings.json
│   └── Program.cs
│
├── dynamic-form-ui/
│   └── src/app/
│       ├── components/
│       ├── models/
│       ├── services/
│       ├── app.routes.ts
│       └── app.config.ts
│
└── README.md
```

## Features

- Dynamic form rendering based on backend JSON configuration.
- Supports text, dropdown, multi-select dropdown, radio, checkbox, image upload, and video upload.
- Dynamic Reactive Form generation.
- Required field, minimum length, maximum length, and regex validation.
- Multi-select maximum selection validation.
- File extension and file size validation.
- Server-side validation.
- Submission persistence in SQL Server.
- Submission ID generation.
- Retrieve submission details using submission ID.
- Success and error messages.
- Prevention of duplicate submissions while a request is in progress.
- Submit another response without refreshing the page.
- Graceful handling of unsupported field types.

## Database Schema

Table: `FormSubmissions`

| Column | Data Type |
|---|---|
| SubmissionId | UNIQUEIDENTIFIER (Primary Key) |
| FormId | NVARCHAR(100) |
| AnswersJson | NVARCHAR(MAX) |
| SubmittedAt | DATETIME2 |

Answers are stored as JSON to support different form structures.

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/forms/{formId}` | Retrieve form definition |
| POST | `/api/forms/{formId}/submissions` | Submit answers |
| POST | `/api/forms/{formId}/submissions/upload` | Submit answers with files |
| GET | `/api/forms/submissions/{submissionId}` | Retrieve submission by ID |

## Running the Application

### Backend

1. Open the `DynamicFormAPI` folder.
2. Configure the SQL Server connection string in `appsettings.Development.json`.
3. Create the `DynamicFormDB` database and `FormSubmissions` table.
4. Run:

```bash
dotnet restore
dotnet run
```

Backend URL: `http://localhost:5024`

Swagger: `http://localhost:5024/swagger`

### Frontend

1. Open the `dynamic-form-ui` folder.
2. Install dependencies:

```bash
npm install
```

3. Start Angular:

```bash
ng serve
```

Frontend URL: `http://localhost:4200`

Open the sample form:

`http://localhost:4200/forms/employee-onboarding`

## Validation Strategy

Validation is implemented at two levels:

**Frontend**
- Angular Reactive Forms.
- Dynamic validators generated from form configuration.
- File extension and size checks.
- Field-level validation messages.

**Backend**
- Validates required fields.
- Validates data types and text constraints.
- Checks dropdown and radio selections against configured options.
- Validates multi-select arrays and selection limits.
- Validates checkbox requirements.
- Validates uploaded file types and sizes.

Only valid submissions are persisted.

## Architecture

The application follows a layered architecture:

Angular Component → API Service → Controller → Business Service → Validator / Repository → SQL Server

The frontend handles user interaction and immediate validation. The backend independently validates incoming requests before persistence.

## Future Enhancements

- Store form definitions in SQL Server instead of in-memory configuration.
- Add form creation and editing screens.
- Add authentication and authorization.
- Add pagination and filtering for submissions.
- Add automated unit and integration tests.
- Deploy frontend and backend to cloud hosting.
