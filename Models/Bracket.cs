namespace WebApplication11.Models;

public class Bracket
{
    public int Id { get; set; }
    public List<MatchGame> Matches { get; set; } = new();

    public List<MatchGame> GetMatchesForRound(int round)
        => Matches.Where(m => m.Round == round).ToList();
}
