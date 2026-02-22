# asp.netcore-bookstore-api-inmemory-validation
ASP.NET Core Web API for a book catalog with CRUD, in-memory service layer, validations, Swagger, and proper HTTP status codes.


## How the code works

Book (Model)
Defines what a book looks like: title, author, genre, ISBN, price, publication year, quantity, etc. This is the object ASP.NET creates from the JSON you send in Swagger.

BookService (Service layer)
Works like a mini database using an in-memory List<Book>.

Add: generates BookId and stores the book in the list

Get: reads from the list (all / by id / filters)

Update/Delete: finds by id, then edits/removes

Duplicate ISBN check belongs here because it depends on what’s already in the list

BookController (API layer)
Exposes endpoints and converts service results into HTTP responses.

If service returns a book/list → return it with 200 OK

If creation succeeds → return 201 Created

If update/delete succeeds → return 204 No Content

If validation fails → return 400 Bad Request

If id not found → return 404 Not Found

If ISBN already exists → return 409 Conflict

### Testing
Swagger UI is used to send requests and see responses (status codes + returned data).

In `Program.cs` the service is registered as:
### Why Singleton matters

BookService is registered as Singleton so the same in-memory list stays available across requests while the app is running. Restarting the app clears the data.
```csharp
builder.Services.AddSingleton<BookService>();


