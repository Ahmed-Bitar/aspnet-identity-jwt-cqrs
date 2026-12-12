using MediatR;
using ProjectLib.Data;
using ProjectLib.Data.Model;
using ProjectLib.CQRS.Queries;
using Microsoft.EntityFrameworkCore;

namespace ProjectLib.CQRS.Handlers
{
    public class GetClientByIdHandler : IRequestHandler<GetClientByIdQuery, Client>
    {
        private readonly AppDbContext _context;

        public GetClientByIdHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Client> Handle(GetClientByIdQuery request, CancellationToken cancellationToken)
        {
            return await _context.Users.OfType<Client>()
                        .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);
        }
    }
}
