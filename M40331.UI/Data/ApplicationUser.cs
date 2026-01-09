using Microsoft.AspNetCore.Identity;

namespace M40331.UI.Data
{
    public class ApplicationUser: IdentityUser
    {

        public byte[]? Avatar { get; set; }
    }
}
