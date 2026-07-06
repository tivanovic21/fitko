using Fitko.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fitko.Data.Extensions;

public static class UserDbContextExtensions
{
    public static Task<bool> UserNameExistsAsync(
        this FitkoDbContext dbContext,
        string firstName,
        string lastName)
    {
        var normalizedFirstName = firstName.ToUpperInvariant();
        var normalizedLastName = lastName.ToUpperInvariant();

        return dbContext.Users.AnyAsync(user =>
            user.FirstName.ToUpper() == normalizedFirstName &&
            user.LastName.ToUpper() == normalizedLastName);
    }

    public static Task<User?> FindUserByUidAsync(this FitkoDbContext dbContext, string uid)
    {
        return dbContext.Users.FirstOrDefaultAsync(user => user.Uid == uid);
    }

    public static Task<User?> FindUserByNameAsync(
        this FitkoDbContext dbContext,
        string firstName,
        string lastName)
    {
        var normalizedFirstName = firstName.ToUpperInvariant();
        var normalizedLastName = lastName.ToUpperInvariant();

        return dbContext.Users.FirstOrDefaultAsync(user =>
            user.FirstName.ToUpper() == normalizedFirstName &&
            user.LastName.ToUpper() == normalizedLastName);
    }

    public static async Task<User> CreateUserAsync(
        this FitkoDbContext dbContext,
        string firstName,
        string lastName)
    {
        var user = new User
        {
            Uid = Guid.NewGuid().ToString(),
            FirstName = firstName,
            LastName = lastName
        };

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();

        return user;
    }
}
