using MediatR;
using ProjectLib.Data;
using ProjectLib.Data.Model;
using ProjectLib.CQRS.Commands;

namespace ProjectLib.CQRS.Handlers
{
    public class InsertClientHandler : IRequestHandler<InsertClientCommand, Client>
    {
        private readonly AppDbContext _context;

        public InsertClientHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Client> Handle(InsertClientCommand request, CancellationToken cancellationToken)
        {
            await _context.Users.AddAsync(request.client, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return request.client;
        }
    }
}
