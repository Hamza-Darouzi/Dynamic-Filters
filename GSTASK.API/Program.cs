var builder = WebApplication.CreateBuilder(args);


builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication(builder.Configuration);
builder.Services.AddPresentation();

var app = builder.Build();
app.MapControllers();
app.UseCors("Default");
app.UseSwagger();
app.UseSwaggerUI(o =>
{
    o.DocExpansion(DocExpansion.None);
});
app.UseHttpsRedirection();

app.Use(
    async (context, next) =>
    {
        context.Response.Headers.Add("X-Developed-By", "Eng Hamza Darouzi");
        context.Response.Headers.Add("X-Version", "1.0.0");
        await next.Invoke();
    }
);
//await SeedDataBase.Seed(app);
app.Run();

