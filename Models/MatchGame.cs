namespace WebApplication11.Models;

public class MatchGame
{
    public int Id { get; set; }
    public int Round { get; set; }

    public User Player1 { get; set; }
    public User Player2 { get; set; }
    public User Winner { get; set; }

    public void Play(User winner)
    {
        Winner = winner;
    }
}
