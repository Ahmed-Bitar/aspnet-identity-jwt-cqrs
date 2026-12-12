using MediatR;
using ProjectLib.Data.Model;

namespace ProjectLib.CQRS.Queries
{
    public record GetClientByIdQuery(int Id) : IRequest<Client>;
}
