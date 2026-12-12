using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectLib.Data.Model
{
    public class ApplicationRole : IdentityRole<int>
    {
   
        public ApplicationRole()
        {
        }


        public ApplicationRole(string roleName) : base(roleName)
        {

        }
    }
}

