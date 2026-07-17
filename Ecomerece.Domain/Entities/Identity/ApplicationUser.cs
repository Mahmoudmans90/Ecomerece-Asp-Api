using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Domain.Entities.Identity
{
    public class ApplicationUser :IdentityUser
    {
        public string DisplayName { get; set; } = null!;
        public Address? Address { get; set; } 

    }
}
