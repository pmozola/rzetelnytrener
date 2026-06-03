using MediatR;
using ReliableCoach.Application.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ReliableCoach.Application.Handlers.Queries.GetCoaches;

public class GetCoachQueryHandler(CoachDbContext context) : IRequestHandler<GetCoachQuery, GetCoachQueryResponse?>
{
    public async Task<GetCoachQueryResponse?> Handle(GetCoachQuery request, CancellationToken cancellationToken)
    {
        var coach = await context.Coaches
            .Where(c => c.Id == request.Id)
            .Select(c => new { c.Id, c.FirstName, c.LastName })
            .FirstOrDefaultAsync(cancellationToken);

        if (coach is null) return null;

        var comments = await context.Set<Domain.Review>()
            .Where(r => r.CoachId == request.Id && r.Visible)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new GetCoachCommentResponse(r.Comment, r.CreatedAt, r.Rating, r.Reviewer.Name ?? "Unknown"))
            .ToArrayAsync(cancellationToken);

        return new GetCoachQueryResponse(coach.FirstName, coach.LastName, coach.Id, comments);
    }
}

public record GetCoachQuery(int Id) : IRequest<GetCoachQueryResponse?>;

public record GetCoachCommentResponse(string Comment, DateTimeOffset CreatedAt, int Rating, string? ReviewerName);

public record GetCoachQueryResponse(string FirstName, string LastName, int Id, GetCoachCommentResponse[] Comments);

