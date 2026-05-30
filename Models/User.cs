namespace UserMangement.Models;

public sealed record User(Guid Id, string FirstName, string LastName, string Email);

public interface IUserRequest
{
    string FirstName { get; }
    string LastName { get; }
    string Email { get; }
}

public sealed record UserCreateRequest(string FirstName, string LastName, string Email) : IUserRequest;

public sealed record UserUpdateRequest(string FirstName, string LastName, string Email) : IUserRequest;
