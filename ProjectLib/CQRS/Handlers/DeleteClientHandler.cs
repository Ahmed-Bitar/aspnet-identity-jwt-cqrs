using MediatR;
using ProjectLib.Data;
using ProjectLib.CQRS.Commands;
using Microsoft.EntityFrameworkCore;
using ProjectLib.Data.Model;

namespace ProjectLib.CQRS.Handlers
{
    public class DeleteClientHandler : IRequestHandler<DeleteClientCommand, bool>
    {
        private readonly AppDbContext _context;

        public DeleteClientHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(DeleteClientCommand request, CancellationToken cancellationToken)
        {
            var client = await _context.Users.OfType<Client>().FirstOrDefaultAsync(c => c.Id == request.id, cancellationToken);
            if (client == null) return false;

            _context.Users.Remove(client);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
