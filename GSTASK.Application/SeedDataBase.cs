
using Microsoft.AspNetCore.Builder;
using GSTASK.Infrastructure.Presistence.Database;

namespace GSTASK.Application;

public class SeedDataBase
{
    public static async Task Seed(IApplicationBuilder app)
    {
        var services = app.ApplicationServices.CreateScope().ServiceProvider;
        var context = services.GetService<AppDbContext>()!;
        await SeedUsers(context);
        await SeedArticles(context);
        await SeedComments(context);
    }

  
    public static async Task SeedUsers(AppDbContext context)
    {
        if (!context.Users.Any())
        {
            var users = new List<User>
            {
                     new User (id :new Guid("98e4f969-cd17-4ab4-a04b-b4eba4cde36b"),
                               email:"hamza@gmail.com",
                               username:"Hamza",
                               gender:true,
                               age : 23),
                     new User (id :new Guid("89e4f969-cd17-4ab4-a04b-b4eba4cde36b"),
                               email:"dania@gmail.com",
                               username:"Dania",
                               gender:false,
                               age : 25),
                     new User (id :new Guid("22e4f969-cd17-4ab4-a04b-b4eba4cde36b"),
                               email:"aya@gmail.com",
                               username:"Aya",
                               gender:false,
                               age : 24)

            };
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

}