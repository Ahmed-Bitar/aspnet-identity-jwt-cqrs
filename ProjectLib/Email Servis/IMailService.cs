
using Microsoft.AspNetCore.Mvc;

namespace Jwt_Taken.Servis
{
    public interface IMailService
    {
        Task<IActionResult> SendingTask(int id);
    }
}