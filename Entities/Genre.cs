using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace StanleyMovieBackEndAPI.Entities
{
    public class Genre
    {
        public int Id { get; set; }

        public required string Name { get; set; }
    }
}
