using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace MovieAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        // Movie class definition
        public class Movie
        {
            public int Id { get; set; }
            public string Title { get; set; } = "";
            public int Year { get; set; }
            public string Director { get; set; } = "";
            public string Genre { get; set; } = "Action";
        }

        // Sample movies list
        private static List<Movie> movies = new List<Movie>
        {
            new Movie { Id = 1, Title = "The Matrix", Year = 1999, Director = "Wachowskis", Genre = "Sci-Fi" },
            new Movie { Id = 2, Title = "Inception", Year = 2010, Director = "Christopher Nolan", Genre = "Action" },
            new Movie { Id = 3, Title = "Parasite", Year = 2019, Director = "Bong Joon-ho", Genre = "Drama" }
        };

        // GET: api/movies
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(movies);
        }

        // POST: api/movies
        [HttpPost]
        public IActionResult Post([FromBody] Movie newMovie)
        {
            if (newMovie == null)
                return BadRequest("Movie data is required");

            // Generate new ID
            newMovie.Id = movies.Count > 0 ? movies.Max(m => m.Id) + 1 : 1;
            movies.Add(newMovie);
            
            return Ok(newMovie);
        }

        // DELETE: api/movies/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var movie = movies.FirstOrDefault(m => m.Id == id);
            if (movie == null)
                return NotFound($"Movie with ID {id} not found");

            movies.Remove(movie);
            return Ok(new { message = $"Movie {id} deleted successfully" });
        }
    }
}