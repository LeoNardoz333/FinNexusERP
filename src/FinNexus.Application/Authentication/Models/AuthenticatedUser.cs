namespace FinNexus.Application.Authentication.Models;

public record AuthenticatedUser(
    Guid Id,
    string Email,
    IReadOnlyCollection<string> Roles
);