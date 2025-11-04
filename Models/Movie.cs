using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MoviesManager.Models
{
    public class Movie
    {

        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Title must be between 1 and 200 characters")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Director is required")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Director must be between 1 and 100 characters")]
        public string Director { get; set; }

        [Required(ErrorMessage = "Genre is required")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Genre must be between 1 and 50 characters")]
        public string Genre { get; set; }

        [Required(ErrorMessage = "Year is required")]
        [Range(1800, 2100, ErrorMessage = "Year must be between 1800 and 2100")]
        public int Year { get; set; }

        [Required(ErrorMessage = "Rating is required")]
        [Range(0.0, 10.0, ErrorMessage = "Rating must be between 0 and 10")]
        public double Rating { get; set; }
    }
}
