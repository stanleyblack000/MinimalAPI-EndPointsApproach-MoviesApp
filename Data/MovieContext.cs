using Microsoft.EntityFrameworkCore;
using StanleyMovieBackEndAPI.Entities;

namespace StanleyMovieBackEndAPI.Data
{
    public class MovieContext(DbContextOptions<MovieContext> options) : DbContext(options)
    {
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Genre> Genres { get; set; }





        //Method to seed data into our database
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Action"},
                new Genre { Id = 2, Name = "Sci-Fi" },
                new Genre { Id = 3, Name = "Fantasy" },
                new Genre { Id = 4, Name = "Horror" },
                new Genre { Id = 5, Name = "Romance" },
                new Genre { Id = 6, Name = "Anime" }
                );
            modelBuilder.Entity<Movie>().HasData(
                new Movie { Id = 1, Name = "Averngers End Game", GenreId = 1, Price = 12.99M, ReleaseDate = new DateOnly(2019, 4, 26) },
                new Movie { Id = 2, Name = "Dune. Part Two", GenreId = 2, Price = 10.00M, ReleaseDate = new DateOnly(2024, 2, 28) },
                new Movie { Id = 3, Name = "Furiosa: A Mad Max Saga ", GenreId = 3, Price = 8.50M, ReleaseDate = new DateOnly(2024, 5, 23) },
                new Movie { Id = 4, Name = "Abigail", GenreId = 4, Price = 10.99M, ReleaseDate = new DateOnly(2024, 4, 19) },
                new Movie { Id = 5, Name = "Everybody Loves Jenifa", GenreId = 5, Price = 18.55M, ReleaseDate = new DateOnly(2024, 11, 19) },
                new Movie { Id = 6, Name = "One Piece", GenreId = 6, Price = 40.00M, ReleaseDate = new DateOnly(1999, 10, 20) }
                );
        }
    }
}
