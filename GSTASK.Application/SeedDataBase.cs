
using Microsoft.AspNetCore.Builder;
using GSTASK.Infrastructure.Presistence.Database;

namespace GSTASK.Application;

public class SeedDataBase
{
    public static async Task Seed(IApplicationBuilder app)
    {
        var services = app.ApplicationServices.CreateScope().ServiceProvider;
        var context = services.GetService<AppDbContext>()!;
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        await SeedRoles(context,roleManager);
        //await SeedAuthors(context);
        //await SeedAdmins(context);
        //await SeedArticles(context);
        //await SeedComments(context);
    }

  
    public static async Task SeedAuthors(AppDbContext context)
    {
        if (!context.Users.Any())
        {
            var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.NormalizedName.Equals(nameof(Roles.User).ToUpper()));
            var adminRoleId = adminRole.Id;
            var users = new List<Author>
            {
                     new Author (id :new Guid("98e4f969-cd17-4ab4-a04b-b4eba4cde36b"),
                               email:"hamza@gmail.com",
                               username:"Hamza Darouzi",
                               gender:true,
                               age : 23),
                     new Author (id :new Guid("89e4f969-cd17-4ab4-a04b-b4eba4cde36b"),
                               email:"dania@gmail.com",
                               username:"Dania",
                               gender:false,
                               age : 25),
                     new Author (id :new Guid("22e4f969-cd17-4ab4-a04b-b4eba4cde36b"),
                               email:"aya@gmail.com",
                               username:"Aya",
                               gender:false,
                               age : 24)

            };
            // User Roles
            var identityUserRoles = new List<IdentityUserRole<Guid>>(){
            new IdentityUserRole<Guid> {
                RoleId = adminRoleId,
                UserId = new Guid("98e4f969-cd17-4ab4-a04b-b4eba4cde36b")
                },
            new IdentityUserRole<Guid> {
                RoleId = adminRoleId,
                UserId = new Guid("89e4f969-cd17-4ab4-a04b-b4eba4cde36b")
                },
             new IdentityUserRole<Guid> {
                RoleId = adminRoleId,
                UserId = new Guid("22e4f969-cd17-4ab4-a04b-b4eba4cde36b")
                }
            };
            await context.UserRoles.AddRangeAsync(identityUserRoles);
            await context.Users.AddRangeAsync(users);
            await context.SaveChangesAsync();
        }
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
    private static async Task SeedAdmins(AppDbContext context)
    {
        if (!context.Admins.Any())
        {
            var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.NormalizedName.Equals(nameof(Roles.Admin).ToUpper()));
            var adminRoleId = adminRole.Id;
            // Seed Admins
            var admins = new List<Admin>
            {
                    new Admin {
                              Id = new Guid("ffca1799-c358-4417-be51-d768b635d7dd"),
                              UserName = "Hamza",
                              Email = "darouzihamza@gmail.com" ,
                              EmailConfirmed=true,
                              PhoneNumber="963949877185",
                              PhoneNumberConfirmed=true,
                              PasswordHash="AQAAAAIAAYagAAAAENRUHVqoBj5AnzLSfFz2ffsA2odB87s7FsyED+bR519K/JHp+uA3B9K9Smiu1TKMlA==",
                              CreatedAt= DateTime.UtcNow
                    },
                     new Admin {
                              Id = new Guid("ffca1799-c358-4417-be51-d768b635d7ff"),
                              UserName = "Admin",
                              Email = "Admin@gmail.com" ,
                              EmailConfirmed=true,
                              PhoneNumber="963900000000",
                              PhoneNumberConfirmed=true,
                              PasswordHash="AQAAAAIAAYagAAAAEPm0dCSgVAGyjDlR94jCdH6VClQXB4Fyxx5nGTOpZwq9RIqijcEiG1kswx69Hb679g==",
                              CreatedAt= DateTime.UtcNow
                    }
            };
            // User Roles
            var identityUserRoles = new List<IdentityUserRole<Guid>>(){
            new IdentityUserRole<Guid> {
                RoleId = adminRoleId,
                UserId = new Guid("ffca1799-c358-4417-be51-d768b635d7dd")
                },
            new IdentityUserRole<Guid> {
                RoleId = adminRoleId,
                UserId = new Guid("ffca1799-c358-4417-be51-d768b635d7ff")
                }
            };
            await context.UserRoles.AddRangeAsync(identityUserRoles);
            await context.Admins.AddRangeAsync(admins);
            await context.SaveChangesAsync();
        }
    }
    private static async Task SeedRoles(AppDbContext context, RoleManager<IdentityRole<Guid>> roleManager)
    {
        if (roleManager.Roles.Any())
            return;

        var Roles = Enum.GetValues(typeof(Roles)).Cast<Roles>().Select(a => a.ToString());

        foreach (var Role in Roles)
        {
            await roleManager.CreateAsync(
                new IdentityRole<Guid> { Name = Role }
            );
        }
        await context.SaveChangesAsync();
    }
}