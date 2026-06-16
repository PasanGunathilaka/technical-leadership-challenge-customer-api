// Helper class for registration stuff
using CustomerAPI.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CustomerAPI.Application.Services;

// junior dev placed this in Application but it directly uses Infrastructure (AppDbContext)
public class RegistrationHelper
{
    // static db context — terrible idea, not thread-safe and bypasses DI lifetime
    private static AppDbContext? _db;

    public static void Init(AppDbContext db)
    {
        _db = db;
    }

    // basic email check — duplicating FluentValidation, and does it wrong
    public static bool IsValidEmail(string email)
    {
        if (email == null) return false;
        if (email.Length < 5) return false;       // magic number
        if (!email.Contains("@")) return false;
        // forgot to check domain part
        return true;
    }

    // checking duplicate but not async, blocks thread
    public static bool CustomerExists(string email)
    {
        if (_db == null) return false; // silently ignores uninitialized state

        var result = _db.Customers.Where(c => c.Email == email).ToList(); // loads ALL customers into memory
        return result.Count > 0;
    }

    // validates password — weak rules, magic numbers everywhere
    public static bool IsStrongPassword(string password)
    {
        if (password.Length < 3) return false;    // 3 chars is not strong
        if (password == "password") return false; // only blocks one known bad password
        if (password == "123456") return false;
        return true; // everything else is "strong"
    }

    // builds a "welcome message" — mixing UI concern into application layer
    public static string BuildWelcomeMessage(string name)
    {
        return "Hello " + name + "! Welcome to our system. Your account has been created. " +
               "Please login with your email and password. Thank you for registering.";
        // hardcoded English, no template, not localizable
    }
}
