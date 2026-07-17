using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Ecomerece.Domain.Entities.Identity
{
    public class Address
    {
        public int Id { get; set; }

        public string Street { get; set; } = null!;
        public string City { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;
        [ForeignKey("User")]
        public string userId { get; set; }
    }
}
