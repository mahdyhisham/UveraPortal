using DataAccess.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Data.Contexts
{
    public class PortalDbContext : IdentityDbContext<PortalUser>
    {
        private readonly DbContextOptions<PortalDbContext> _options;

        public PortalDbContext(DbContextOptions<PortalDbContext> options): base(options)
        {
            _options = options;
        }

    }
}
