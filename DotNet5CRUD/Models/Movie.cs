using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DotNet5CRUD.Models
{
    public class Movie
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(250)]
        public string Title { get; set; }

        public int Year { get; set; }

        public double Rate { get; set; }

        [Required, MaxLength(250)]
        public string StoryLine { get; set; }

        [Required]
        public byte [] Poster { get; set; }

        public int GenreId { get; set; }

        public Genre Genres { get; set; }


    }
}
