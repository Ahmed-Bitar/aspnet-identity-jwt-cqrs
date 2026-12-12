using MediatR;
using ProjectLib.Data.Model;
using System.Collections.Generic;

namespace ProjectLib.CQRS.Queries
{
    public record GetAllClientsQuery() : IRequest<List<Client>>;
}
