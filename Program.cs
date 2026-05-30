using System.Collections.Concurrent;
using System.Net.Mail;
using UserMangement.Middleware;
using UserMangement.Models;

var builder = WebApplication.CreateBuilder(args);

var users = new ConcurrentDictionary<Guid, User>();

var alice = new User(Guid.NewGuid(), "Alice", "Johnson", "alice.johnson@example.com");
var bob = new User(Guid.NewGuid(), "Bob", "Smith", "bob.smith@example.com");

users[alice.Id] = alice;
users[bob.Id] = bob;

var app = builder.Build();

app.UseHttpsRedirection();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<TokenAuthenticationMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

app.MapGet("/users", () => Results.Ok(users.Values));

app.MapGet("/debug/error", () => {
    throw new InvalidOperationException("Simulated exception for middleware test.");
});

app.MapGet("/users/{id:guid}", (Guid id) =>
{
    return users.TryGetValue(id, out var user) ? Results.Ok(user) : Results.NotFound();
});

app.MapPost("/users", (UserCreateRequest request) =>
{
    var validationError = ValidateUserRequest(request);
    if (validationError is not null)
    {
        return validationError;
    }

    var user = new User(Guid.NewGuid(), request.FirstName.Trim(), request.LastName.Trim(), request.Email.Trim());
    users[user.Id] = user;
    return Results.Created($"/users/{user.Id}", user);
});

app.MapPut("/users/{id:guid}", (Guid id, UserUpdateRequest request) =>
{
    if (!users.ContainsKey(id))
    {
        return Results.NotFound();
    }

    var validationError = ValidateUserRequest(request);
    if (validationError is not null)
    {
        return validationError;
    }

    var updated = new User(id, request.FirstName.Trim(), request.LastName.Trim(), request.Email.Trim());
    users[id] = updated;
    return Results.Ok(updated);
});

app.MapDelete("/users/{id:guid}", (Guid id) =>
{
    return users.TryRemove(id, out _) ? Results.NoContent() : Results.NotFound();
});

app.Run();

static IResult? ValidateUserRequest(IUserRequest? request)
{
    if (request is null)
    {
        return Results.BadRequest(new { Error = "Request body is required." });
    }

    if (string.IsNullOrWhiteSpace(request.FirstName))
    {
        return Results.BadRequest(new { Error = "FirstName is required." });
    }

    if (string.IsNullOrWhiteSpace(request.LastName))
    {
        return Results.BadRequest(new { Error = "LastName is required." });
    }

    if (string.IsNullOrWhiteSpace(request.Email))
    {
        return Results.BadRequest(new { Error = "Email is required." });
    }

    if (!IsValidEmail(request.Email))
    {
        return Results.BadRequest(new { Error = "Email is not a valid email address." });
    }

    return null;
}

static bool IsValidEmail(string email)
{
    try
    {
        _ = new MailAddress(email);
        return true;
    }
    catch
    {
        return false;
    }
}
