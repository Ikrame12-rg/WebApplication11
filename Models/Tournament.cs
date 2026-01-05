
namespace WebApplication11.Models;

public class Tournament
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime StartDate { get; set; }
    public string Status { get; set; } = "CREATED";

    public List<User> Participants { get; set; } = new();
    public Bracket Bracket { get; set; }

    public void Start() => Status = "STARTED";
    public void Finish() => Status = "FINISHED";
}
