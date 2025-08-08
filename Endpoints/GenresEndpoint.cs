using Microsoft.EntityFrameworkCore;
using StanleyMovieBackEndAPI.Data;

namespace StanleyMovieBackEndAPI.Endpoints
{
    public static class GenresEndpoint
    {
        public static RouteGroupBuilder MapGenresEndpoint(this WebApplication app)
        {
            var group = app.MapGroup("genres");

            group.MapGet("/", async (MovieContext movieContext) => await movieContext.Genres.ToListAsync());

            return group;
        }
    }
}
