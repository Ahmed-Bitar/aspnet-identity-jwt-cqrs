using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProjectLib.Data.Model;
using ProjectLib.Data;

namespace ProjectLib.Repo
{
    public class ClientRepo : IClientRepo
    {
        private readonly AppDbContext _context;

        public ClientRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Client>> GetAllClients()
        {
            return await _context.Users.OfType<Client>().ToListAsync();
        }

        public async Task<Client> GetClientById(int id)
        {
            return await _context.Users.OfType<Client>().FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task InsertClient(Client client)
        {
            await _context.Users.AddAsync(client);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateClient(Client client)
        {
            var existing = await GetClientById(client.Id);
            if (existing == null) return false;

            existing.Name = client.Name;
            existing.Age = client.Age;
            existing.Adres = client.Adres;
            existing.Gender = client.Gender;
            existing.PhoneNumber = client.PhoneNumber;
            existing.UserType = client.UserType;

            _context.Users.Update(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteClient(int id)
        {
            var client = await GetClientById(id);
            if (client == null) return false;

            _context.Users.Remove(client);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
