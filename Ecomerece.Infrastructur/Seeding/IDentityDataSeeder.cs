using Ecomerece.Domain.Contracts;
using Ecomerece.Domain.Entities.Identity;
using Ecomerece.Infrastructur.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Infrastructur.Seeding
{
    public class IDentityDataSeeder : IDataSeeder 
    {
        private readonly StoreIdentityDbContext context;
        private readonly UserManager<ApplicationUser> userManger;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly ILogger<IDentityDataSeeder> logger;

        public IDentityDataSeeder(StoreIdentityDbContext context , UserManager<ApplicationUser> userManger , RoleManager<IdentityRole> roleManager , ILogger<IDentityDataSeeder> logger)
        {
            this.context = context;
            this.userManger = userManger;
            this.roleManager = roleManager;
            this.logger = logger;
        }
        public async Task SeedAsync(CancellationToken ct)
        {
            try
            {
                var pendingMigrations = await context.Database.GetPendingMigrationsAsync(ct);
                if (pendingMigrations.Any())
                {
                    await context.Database.MigrateAsync(ct);
                }
                if (!await roleManager.Roles.AnyAsync(ct))
                {
                    await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                }
                if (! await userManger.Users.AnyAsync(ct))
                {
                    var admin = new ApplicationUser()
                    {
                        DisplayName = "Mahmoud mansour",
                        Email = "mahmou@gmail.com",
                        UserName = "Mahmoud",
                        PhoneNumber = "1234567890",
                    };
                    var res = await userManger.CreateAsync(admin);
                    if (res.Succeeded)
                    {
                        await userManger.AddToRoleAsync(admin, "Admin");
                    }
                    else
                    {
                        logger.LogWarning("User did not created");
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Can not Seed Data");
                throw;
            }
        
        }
    }
}
