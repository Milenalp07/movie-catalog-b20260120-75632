using System.ComponentModel.DataAnnotations;

namespace movie_catalog_b20260120_75632.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Genre { get; set; } = string.Empty;

        [Range(1888, 3000)]
        public int ReleaseYear { get; set; }

        [Range(0, 10)]
        public double Rating { get; set; }  


    }
}
