using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Identity;
using Talabat.Infrastructure.Configuration.Identity;

namespace Talabat.Infrastructure.Context
{
    public class IdentityContext : IdentityDbContext<AppUser>
    {
        public IdentityContext(DbContextOptions<IdentityContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            
            builder.ApplyConfiguration(new AppUserAddressConfig());
            //builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
           

            base.OnModelCreating(builder);
        }
    }

}
