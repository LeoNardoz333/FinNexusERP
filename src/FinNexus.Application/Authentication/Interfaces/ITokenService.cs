using FinNexus.Application.Authentication.Models;

namespace FinNexus.Application.Authentication.Interfaces;

public interface ITokenService
{
    TokenResult GenerateToken(AuthenticatedUser user);
}