
using Microsoft.AspNetCore.Builder;
using GSTASK.Infrastructure.Presistence.Database;
using Microsoft.AspNetCore.Identity;

namespace GSTASK.Application;

public class SeedDataBase
{
    public static async Task Seed(IApplicationBuilder app)
    {
        var services = app.ApplicationServices.CreateScope().ServiceProvider;
        var context = services.GetService<AppDbContext>()!;
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var userManager = services.GetRequiredService<UserManager<User>>();

        await SeedRoles(roleManager);
        await SeedAuthors(context, userManager, roleManager);
        await SeedAdmins(context, userManager, roleManager);
        await SeedArticles(context);
        await SeedComments(context);
    }

  
    
    public static async Task SeedArticles(AppDbContext context)
    {
        if (!context.Article.Any())
        {
            var articles = new List<Article>
            {
                     new Article (id:new Guid("77e4f969-cd17-4ab4-a04b-b4eba4cde36b"),
                                  userId:new Guid("98e4f969-cd17-4ab4-a04b-b4eba4cde36b"),
                                  title:"Hamza Article 1",
                                  content:"This is the content of article 1"
                                   ),
                     new Article (id:new Guid("66e4f969-cd17-4ab4-a04b-b4eba4cde36b"),
                                  userId:new Guid("89e4f969-cd17-4ab4-a04b-b4eba4cde36b"),
                                  title:"Aya Article 2",
                                  content:"This is the content of article 2"
                                   ),
                     new Article (id:new Guid("55e4f969-cd17-4ab4-a04b-b4eba4cde36b"),
                                  userId:new Guid("22e4f969-cd17-4ab4-a04b-b4eba4cde36b"),
                                  title:"Dania Article 3",
                                  content:"This is the content of article 1"
                                   ),


            };
            await context.Article.AddRangeAsync(articles);
            await context.SaveChangesAsync();
        }
    }
    public static async Task SeedComments(AppDbContext context)
    {
        if (!context.Comment.Any())
        {
            var comments = new List<Comment>
            {
                     new Comment (userId: new Guid("89e4f969-cd17-4ab4-a04b-b4eba4cde36b"),
                                  articleId : new Guid("77e4f969-cd17-4ab4-a04b-b4eba4cde36b"),
                                  content:"Love It"
                                   ),
                     new Comment (userId: new Guid("22e4f969-cd17-4ab4-a04b-b4eba4cde36b"),
                                  articleId : new Guid("77e4f969-cd17-4ab4-a04b-b4eba4cde36b"),
                                  content:"Nice"
                                   ),
                     new Comment (userId: new Guid("98e4f969-cd17-4ab4-a04b-b4eba4cde36b"),
                                  articleId : new Guid("55e4f969-cd17-4ab4-a04b-b4eba4cde36b"),
                                  content:"Wow !!"
                                   ),


            };
            await context.Comment.AddRangeAsync(comments);
            await context.SaveChangesAsync();
        }
    }

    public static async Task SeedAuthors(AppDbContext context, UserManager<User> userManager,RoleManager<IdentityRole<Guid>> roleManager)
    {
        if (!await context.Users.AnyAsync(u => u is Author))
        {
            var userRole = await roleManager.FindByNameAsync(Roles.User.ToString());

            var authors = new List<Author>
            {
                new Author
                {
                    Id = new Guid("98e4f969-cd17-4ab4-a04b-b4eba4cde36b"),
                    Email = "hamza@gmail.com",
                    UserName = "HamzaDarouzi", 
                    Gender = true,
                    Age = 23,
                    EmailConfirmed = true,
                    LanguageModel = new()
                },
                new Author
                {
                    Id = new Guid("89e4f969-cd17-4ab4-a04b-b4eba4cde36b"),
                    Email = "dania@gmail.com",
                    UserName = "Dania",
                    Gender = false,
                    Age = 25,
                    EmailConfirmed = true,
                    LanguageModel = new()
                },
                new Author
                {
                    Id = new Guid("22e4f969-cd17-4ab4-a04b-b4eba4cde36b"),
                    Email = "aya@gmail.com",
                    UserName = "Aya",
                    Gender = false,
                    Age = 24,
                    EmailConfirmed = true,
                    LanguageModel = new()
                }
            };
            authors[0].LanguageModel.Add("en", "Car");
            authors[0].LanguageModel.Add("ar", "سيارة");
            authors[1].LanguageModel.Add("en", "Pilot");
            authors[1].LanguageModel.Add("ar", "طيار");

            foreach (var author in authors)
            {
                // Create user with password
                var result = await userManager.CreateAsync(author, "Password123!"); // Add a password
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(author, Roles.User.ToString());
                }
            }
        }
    }

    private static async Task SeedAdmins(AppDbContext context, UserManager<User> userManager, RoleManager<IdentityRole<Guid>> roleManager)
    {
        if (!await context.Users.AnyAsync(u => u is Admin))
        {
            var adminRole = await roleManager.FindByNameAsync(Roles.Admin.ToString());

            var admins = new List<Admin>
            {
                new Admin
                {
                    Id = new Guid("ffca1799-c358-4417-be51-d768b635d7dd"),
                    UserName = "Hamza",
                    Email = "darouzihamza@gmail.com",
                    EmailConfirmed = true,
                    PhoneNumber = "963949877185",
                    PhoneNumberConfirmed = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Admin
                {
                    Id = new Guid("ffca1799-c358-4417-be51-d768b635d7ff"),
                    UserName = "Admin",
                    Email = "Admin@gmail.com",
                    EmailConfirmed = true,
                    PhoneNumber = "963900000000",
                    PhoneNumberConfirmed = true,
                    CreatedAt = DateTime.UtcNow
                }
            };

            foreach (var admin in admins)
            {
                // Create admin with password
                var result = await userManager.CreateAsync(admin, "AdminPassword123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, Roles.Admin.ToString());
                }
            }
        }
    }

    private static async Task SeedRoles(RoleManager<IdentityRole<Guid>> roleManager)
    {
        var roles = Enum.GetValues(typeof(Roles)).Cast<Roles>();

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role.ToString()))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid> { Name = role.ToString() });
            }
        }
    }
}