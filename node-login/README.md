# Node.js Login Backend

A simple Express.js backend for user authentication in a didactic game. This is Sprint 1 implementation with basic login functionality.

## Features

- User authentication with username/password
- Role-based access (student/teacher)
- Password hashing with bcrypt
- In-memory user storage
- Basic error handling

## Setup

1. Install dependencies:
```bash
npm install
```

2. Start the server:
```bash
npm start
```

The server will run on `http://localhost:3000`

## API Endpoints

### POST /login
Authenticate a user with username and password.

**Request:**
```bash
curl -X POST http://localhost:3000/login \
  -H "Content-Type: application/json" \
  -d '{"username": "student1", "password": "password123"}'
```

**Response:**
```json
{
  "success": true,
  "message": "Login successful",
  "user": {
    "id": 1,
    "username": "student1",
    "role": "student",
    "name": "Alice Johnson"
  }
}
```

### GET /health
Check if the server is running.

**Request:**
```bash
curl http://localhost:3000/health
```

## Test Users

- **Student**: username=`student1`, password=`password123`
- **Teacher**: username=`teacher1`, password=`password123`

## Development

For development with auto-restart:
```bash
npm run dev
```

## Next Steps (Future Sprints)

- Connect to a real database
- Add JWT tokens for session management
- Implement user registration
- Add password reset functionality
- Add input validation middleware