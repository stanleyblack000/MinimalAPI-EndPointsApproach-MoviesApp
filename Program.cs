using Microsoft.EntityFrameworkCore;
using StanleyMovieBackEndAPI.Data;
using StanleyMovieBackEndAPI.Endpoints;
using Microsoft.AspNetCore.Http.HttpResults;

using Microsoft.Extensions.Hosting;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using System.Runtime.Intrinsics.X86;


var builder = WebApplication.CreateBuilder(args);

//use connection settings from appsettings.json
builder.Services.AddDbContext<MovieContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("MovieDbCS")));


var app = builder.Build();
 
//Asynchronous method to seed data in our database
using(var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<MovieContext>();
        await context.Database.MigrateAsync();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error has occured while migrating to the database");
    }
}

app.MapGet("/", () => "Hello World!");
app.MapMoviesEndpoints();
app.Run();
