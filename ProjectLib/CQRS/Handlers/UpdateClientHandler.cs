using MediatR;
using ProjectLib.Data;
using ProjectLib.Data.Model;
using ProjectLib.CQRS.Commands;
using Microsoft.EntityFrameworkCore;

namespace ProjectLib.CQRS.Handlers
{
    public class UpdateClientHandler : IRequestHandler<UpdateClientCommand, bool>
    {
        private readonly AppDbContext _context;

        public UpdateClientHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(UpdateClientCommand request, CancellationToken cancellationToken)
        {
            var client = await _context.Users.OfType<Client>().FirstOrDefaultAsync(c => c.Id == request.client.Id, cancellationToken);
            if (client == null) return false;

            client.Name = request.client.Name;
            client.Age = request.client.Age;
            client.Adres = request.client.Adres;
            client.Gender = request.client.Gender;
            client.PhoneNumber = request.client.PhoneNumber;
            client.UserType = request.client.UserType;

            _context.Users.Update(client);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
