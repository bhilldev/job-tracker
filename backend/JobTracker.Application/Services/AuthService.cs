using JobTracker.Application.DTOs.Auth;
using JobTracker.Domain.Entities;
using JobTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace JobTracker.Application.Services;

public class AuthService
{
    private readonly AppDbContext _context;
    private readonly PasswordHasher<User> _passwordHasher = new();
    
    public AuthService(AppDbContext context)
    {
        _context = context;
    }

    public string HashPassword(User user, string password)
    {
        return _passwordHasher.HashPassword(user, password);
    }

    public PasswordVerificationResult VerifyPassword(
        User user,
        string providedPassword)
    {
        return _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            providedPassword
        );
    }
}
