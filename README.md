# PolicyNotesService

A microservice for managing internal notes for customer insurance policies, built with .NET

## Getting Started

### Prerequisites

- .NET 8 SDK or later
- A code editor (Visual Studio, VS Code, or Rider)

### Installation and Running

1. Clone the repository.
2. Restore dependencies:
   ```bash
   dotnet restore
   ```
3. Run the application:
   ```bash
   dotnet run --project PolicyNotesService.API
   ```
   The API will start on `http://localhost:5245`.

## API Endpoints

- `POST /notes` - Create a new note
- `GET /notes` - Get all notes
- `GET /notes/{id}` - Get a specific note by ID
- `GET /notes/policy/{policyNumber}` - Get notes by policy number
- `PUT /notes/{id}` - Update a note
- `DELETE /notes/{id}` - Delete a note

## Testing

Run all tests:

```bash
dotnet test
```

### Unit Tests (PolicyNotesService.UnitTests)

- CreateNoteAsync - Creates a note successfully
- CreateNoteAsync - Throws exception for empty policy number
- CreateNoteAsync - Throws exception for empty note
- GetAllNotesAsync - Returns all notes
- GetNoteByIdAsync - Returns note when found
- GetNoteByIdAsync - Returns null when not found
- GetNotesByPolicyNumberAsync - Returns notes for policy number
- GetNotesByPolicyNumberAsync - Throws exception for empty policy number
- UpdateNoteAsync - Updates note successfully
- UpdateNoteAsync - Returns null when note not found
- UpdateNoteAsync - Throws exception for empty note
- DeleteNoteAsync - Deletes note successfully
- DeleteNoteAsync - Returns false when note not found

### Integration Tests (PolicyNotesService.IntegrationTests)

- POST /notes - Returns 201 Created
- POST /notes - Returns 400 Bad Request for invalid data (empty policy number)
- POST /notes - Returns 400 Bad Request for invalid data (empty note)
- GET /notes - Returns 200 OK
- GET /notes - Returns empty array when no notes exist
- GET /notes/{id} - Returns 200 OK when found
- GET /notes/{id} - Returns 404 Not Found when missing
- GET /notes/policy/{policyNumber} - Returns 200 OK with filtered notes
- PUT /notes/{id} - Returns 200 OK when updated
- PUT /notes/{id} - Returns 404 Not Found when note doesn't exist
- DELETE /notes/{id} - Returns 204 No Content when deleted
- DELETE /notes/{id} - Returns 404 Not Found when note doesn't exist
