using System.Security.Claims;
using WebApplication11.Data;
using WebApplication11.Models;

namespace WebApplication11.GraphQL;

public class Queries
{
    public IQueryable<Tournament> GetTournaments(
        [Service] AppDbContext db)
        => db.Tournaments;

    public IQueryable<MatchGame> MyMatches(
        ClaimsPrincipal user,
        [Service] AppDbContext db)
    {
        int userId = int.Parse(
            user.FindFirstValue(ClaimTypes.NameIdentifier));

        return db.Matches.Where(m =>
            m.Player1.Id == userId ||
            m.Player2.Id == userId);
    }
}
