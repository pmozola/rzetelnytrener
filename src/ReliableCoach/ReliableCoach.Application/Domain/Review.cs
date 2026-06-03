namespace ReliableCoach.Application.Domain;

public class Review
{
    public int ReviewId { get; init; }
    public int CoachId { get; init; }
    public int ReviewerId { get; init; }
    public int PlatformId { get; init; }
    public int Rating { get; init; }
    public required string Comment { get; init; }
    public int CoachingDurationInMonths { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public bool Visible { get; init; }
    
    public required Coach Coach { get; init; }
    public required Reviewer Reviewer { get; init; }
    public required Platform CoachedAtPlatform { get; init; }
    public List<CoachType> Coached { get; init; } = new();
}