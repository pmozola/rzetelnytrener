using MediatR;
using Microsoft.EntityFrameworkCore;
using ReliableCoach.Application.Infrastructure;

namespace ReliableCoach.Application.Handlers.Queries.GetCoaches;

public class GetCoachesQueryHandler(CoachDbContext context)
    : IRequestHandler<GetCoachesQuery, GetCoachesQueryResponse[]>
{
    public Task<GetCoachesQueryResponse[]> Handle(GetCoachesQuery request, CancellationToken cancellationToken)
    {
        var name = request.CoachName.Trim();
        var query = context.Coaches.AsQueryable();

        var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var userSearchForFirstAndLastName = parts.Length >= 2;

        if (userSearchForFirstAndLastName)
        {
            var firstPart = parts[0];
            var lastPart = parts[^1];

            query = query.Where(x =>
                (x.FirstName.Contains(firstPart) && x.LastName.Contains(lastPart)) ||
                (x.FirstName.Contains(lastPart) && x.LastName.Contains(firstPart)));
        }
        else
        {
            query = query.Where(x => x.FirstName.Contains(name) || x.LastName.Contains(name));
        }

        return query
            .Select(x => new GetCoachesQueryResponse(x.FirstName, x.LastName, x.Id))
            .ToArrayAsync(cancellationToken);
    }
}