# NoteApi
This project is a ASP.NET application for managing online notes list.

## Features
- Notes managing
- Register and login in
- Passwords hashing
- Authentication

## Technologies
- ASP.NET
- Entity Framework Core
- JwtBearer
- BCrypt
- Postgress

## Usage

Add "NoteApi" Postgress connection string and "JwtOptions:SecretKey" in appsenttings.json

### Base URL
```
http://localhost:5088/api
```

### Get All Notes

- **URL**: `/note`
- **Method**: `GET`
- **Response**: List of all user notes

**Example Response**:
```json
[
  {
    "title": "string",
    "content": "string",
    "createdAt": "2026-03-18T17:52:54.267Z"
  }
]
```

### Create Note

- **URL**: `/note`
- **Method**: `POST`
- **Request Body**:
```json
{
  "title": "string",
  "content": "string"
}
```

### Register User

- **URL**: `/register`
- **Method**: `POST`
- **Request Body**:
```json
{
  "email": "string@gmail.com",
  "password": "string"
}
```

### Login User

- **URL**: `/login`
- **Method**: `POST`
- **Request Body**:
```json
{
  "email": "string@gmail.com",
  "password": "string"
}
```
