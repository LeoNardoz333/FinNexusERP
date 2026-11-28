namespace FinNexus.Application.Authentication.Models;

public record TokenResult(
    string AccessToken,
    DateTime ExpiresAtUtc
);