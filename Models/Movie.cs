using System.ComponentModel.DataAnnotations;
// this defines the movie model and sets rules for the database entering
namespace Mission6Assignment.Models
{
    public class Movie
    {
        //these are all the keys 
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Title { get; set; }

        [Required, StringLength(50)]
        public string Director { get; set; }

        [Required, StringLength(50)]
        public string Genre { get; set; }

        [Required, Range(1888, 2100)]
        public int Year { get; set; }

        [Required]
        public string Rating { get; set; } // G, PG, PG-13, R

        public bool Edited { get; set; } = false;

        public string? LentTo { get; set; }

        [StringLength(25)]
        public string? Notes { get; set; }
    }
}