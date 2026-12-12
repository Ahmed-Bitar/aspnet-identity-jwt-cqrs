using MediatR;
using ProjectLib.Data;
using ProjectLib.Data.Model;
using ProjectLib.CQRS.Queries;
using Microsoft.EntityFrameworkCore;

namespace ProjectLib.CQRS.Handlers
{
    public class GetAllClientsHandler : IRequestHandler<GetAllClientsQuery, List<Client>>
    {
        private readonly AppDbContext _context;

        public GetAllClientsHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Client>> Handle(GetAllClientsQuery request, CancellationToken cancellationToken)
        {
            return await _context.Users.OfType<Client>().ToListAsync(cancellationToken);
        }
    }
}
