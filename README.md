# Serilog Student Directory API

## Project Overview
A RESTful Student Directory API developed using ASP.NET Core Web API (.NET 10) with Serilog logging.

## Technologies Used
- C#
- ASP.NET Core Web API
- .NET 10
- Serilog.AspNetCore
- Serilog Console Sink
- Serilog File Sink

## Features
- Get all students
- Get student by ID
- Add a new student
- Delete a student
- Information logging
- Warning logging
- Error logging
- Daily rolling log files

## Logging Configuration
- Console logging
- File logging
- Daily log file generation in the logs folder

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/students | Get all students |
| GET | /api/students/{id} | Get student by ID |
| POST | /api/students | Add student |
| DELETE | /api/students/{id} | Delete student |

## Testing
API endpoints tested using Postman.

## Author
Muthamizhini
