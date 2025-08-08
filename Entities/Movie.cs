using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace StanleyMovieBackEndAPI.Entities
{
    public class Movie
    {
        [Required]
        
        public int Id { get; set; }
        public required string Name { get; set; }

        [Required]
        [Range(1,100)]
        public decimal Price { get; set; }

        //Navigation Property
        [ValidateNever]
        public Genre? Genre { get; set; }

        //ForeignKey
        public int GenreId { get; set; }

        public DateOnly ReleaseDate { get; set; }
    }
}
