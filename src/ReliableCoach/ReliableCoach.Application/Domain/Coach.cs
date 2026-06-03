namespace ReliableCoach.Application.Domain;

public class Coach(string firstName, string lastName)
{
    public int Id { get; set; }
    public string FirstName { get; private set; } = firstName;
    public string LastName { get; private set; } = lastName;
    public string? Email { get; private set; }
    public string? PhoneNumber { get; private set; }
    public string? Website { get; private set; }
    public CoachType[] CoachTypes { get; private set; } = [];
}

public class Platform
{
    public int PlatformId { get; init; }
    public string PlatformName { get; init; } = string.Empty;
}
