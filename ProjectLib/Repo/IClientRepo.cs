using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectLib.Data.Model;

namespace ProjectLib.Repo
{
    public interface IClientRepo
    {
        Task<List<Client>> GetAllClients();
        Task<Client> GetClientById(int id);
        Task InsertClient(Client client);
        Task<bool> UpdateClient(Client client);
        Task<bool> DeleteClient(int id);
    }
}
