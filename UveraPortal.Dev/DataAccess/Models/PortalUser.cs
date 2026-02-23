using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Models
{
    public class PortalUser :IdentityUser
    {
        public string FirstName { get; set; }=null!;
        public string LastName { get; set; }=null!;
    }
}
