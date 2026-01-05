using WebApplication11.Data;
using WebApplication11.Models;
using WebApplication11.Services;

namespace WebApplication11.GraphQL;

public class Mutations
{
    public async Task<User> Register(
        string firstName,
        string lastName,
        string email,
        string password,
        [Service] AppDbContext db)
    {
        var user = new User
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return user;
    }

    public string Login(
        string email,
        string password,
        [Service] AppDbContext db,
        [Service] JwtService jwt)
    {
        var user = db.Users.FirstOrDefault(u => u.Email == email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            throw new Exception("Invalid credentials");
        }

        return jwt.GenerateToken(user);
    }

    public async Task<Tournament> CreateTournament(
        string name,
        [Service] AppDbContext db)
    {
        var tournament = new Tournament
        {
            Name = name,
            StartDate = DateTime.Now,
            Status = "CREATED"
        };

        db.Tournaments.Add(tournament);
        await db.SaveChangesAsync();

        return tournament;
    }
}
