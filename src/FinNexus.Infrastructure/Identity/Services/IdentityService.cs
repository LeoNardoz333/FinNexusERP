using FinNexus.Application.Authentication.Interfaces;
using FinNexus.Application.Authentication.Models;
using Microsoft.AspNetCore.Identity;

namespace FinNexus.Infrastructure.Identity.Services;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentityService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<AuthenticatedUser?> ValidateCredentialsAsync(
        string email, 
        string password, 
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
            return null;
            
        var isPasswordValid  = await _userManager.CheckPasswordAsync(user, password);

        if (!isPasswordValid)
            return null;

        var roles = await _userManager.GetRolesAsync(user);

        return new AuthenticatedUser(
            user.Id,
            user.Email ?? string.Empty,
            roles.ToArray()
        );
    }
}