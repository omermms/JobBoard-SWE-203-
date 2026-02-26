using JobBoard.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public static class SeedIdentityData
{
    private const string adminUser="Admin";
    private const string adminPassword="Admin_12345";
    private const string regularUser="User";
    private const string regularUserPassword="UserPassword_123";
    private const string adminRole="Admin";
    private const string userRole="User";


    public static void IdentityTestUser(IApplicationBuilder app)
    {
        var context=app.ApplicationServices.CreateScope().ServiceProvider.GetRequiredService<ApplicationDbContext>();
        if (context.Database.GetPendingMigrations().Any())
        {
            context.Database.Migrate();
        }

    var scope=app.ApplicationServices.CreateScope();
    var userManager=scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();           
    var roleManager=scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    if (!roleManager.RoleExistsAsync(adminRole).Result)
    {
        roleManager.CreateAsync(new IdentityRole(adminRole)).Wait();
    }
    
    if (!roleManager.RoleExistsAsync(userRole).Result)
    {
        roleManager.CreateAsync(new IdentityRole(userRole)).Wait();
    }    

    var admin = userManager.FindByNameAsync(adminUser).Result;

    if (admin == null)
    {
        var newAdmin = new IdentityUser
        {
            UserName=adminUser,
            Email="admin@jobboard.com",
            EmailConfirmed = true,
            PhoneNumber = "53212345678"
        };
        
        var result = userManager.CreateAsync(newAdmin, adminPassword).Result;
        if(result.Succeeded){userManager.AddToRoleAsync (newAdmin, adminRole). Wait();}

    }
    
    var regular = userManager.FindByNameAsync(regularUser).Result;
    if (regular == null)
    {
        var newUser = new IdentityUser
        {
            UserName=regularUser,
            Email="user@jobboard.com",
            EmailConfirmed = true,
            PhoneNumber = "1234567890"
        };
        
        var result = userManager.CreateAsync(newUser, regularUserPassword).Result;
        if(result.Succeeded){userManager.AddToRoleAsync (newUser, userRole). Wait();}

    }




    }
}    