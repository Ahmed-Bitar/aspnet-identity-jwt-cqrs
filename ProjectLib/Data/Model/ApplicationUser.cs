using Microsoft.AspNetCore.Identity;

namespace ProjectLib.Data.Model
{
    public class ApplicationUser : IdentityUser<int>
    {
        internal object AspNetUsers;

        public string Name { get; set; }
        public bool IsDeleted { get; set; } = false;

        public string Gender { set; get; }
    
        public string UserType { get; set; }
        public string PhoneNumber { get; set; }

    }
}
