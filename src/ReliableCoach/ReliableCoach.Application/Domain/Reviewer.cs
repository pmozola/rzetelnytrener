namespace ReliableCoach.Application.Domain;

public class Reviewer
{
    public int ReviewerId { get; set; }
    public required string Name { get;  init; }
    public required string Ip { get; init; }
}