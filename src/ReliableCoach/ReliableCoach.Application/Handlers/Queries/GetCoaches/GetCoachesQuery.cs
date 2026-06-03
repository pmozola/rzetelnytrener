using MediatR;

namespace ReliableCoach.Application.Handlers.Queries.GetCoaches;

public record GetCoachesQuery(string CoachName) : IRequest<GetCoachesQueryResponse[]>;