using FinNexus.Application.Authentication.Models;

namespace FinNexus.Application.Authentication.Interfaces;

public interface IIdentityService
{
    Task<AuthenticatedUser?> ValidateCredentialsAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default
    );
}