using Microsoft.AspNetCore.Mvc;
using MoviesManager.Models;
using System.Collections.Generic;
using System.Linq;

namespace MoviesManager.Controllers
{
    public class MoviesController : Controller
    {
        // In-memory list of movies
        private static List<Movie> movies = new List<Movie>
        {
            new Movie { Id = 1, Title = "Inception", Director = "Christopher Nolan", Genre = "Sci-Fi", Year = 2010, Rating = 8.8 },
            new Movie { Id = 2, Title = "The Dark Knight", Director = "Christopher Nolan", Genre = "Action", Year = 2008, Rating = 9.0 },
            new Movie { Id = 3, Title = "Interstellar", Director = "Christopher Nolan", Genre = "Adventure", Year = 2014, Rating = 8.6 },
            new Movie { Id = 4, Title = "Parasite", Director = "Bong Joon-ho", Genre = "Thriller", Year = 2019, Rating = 8.6 },
            new Movie { Id = 5, Title = "Avengers: Endgame", Director = "Anthony Russo", Genre = "Superhero", Year = 2019, Rating = 8.4 }
        };

        // GET: Movies
        public IActionResult Index()
        {
            return View(movies);
        }

        // GET: Movies/Details/5
        public IActionResult Details(int id)
        {
            var movie = movies.FirstOrDefault(m => m.Id == id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        //GET: Movies/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Movies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Movie movie)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            movie.Id = movies.Max(m => m.Id) + 1;
            movies.Add(movie);
            return RedirectToAction(nameof(Index));
        }

        // GET: Movies/Edit/5
        public IActionResult Edit(int id)
        {
            var movie = movies.FirstOrDefault(m => m.Id == id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        // POST: Movies/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Movie updatedMovie)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var movie = movies.FirstOrDefault(m => m.Id == updatedMovie.Id);
            if (movie == null) return NotFound();

            movie.Title = updatedMovie.Title;
            movie.Director = updatedMovie.Director;
            movie.Genre = updatedMovie.Genre;
            movie.Year = updatedMovie.Year;
            movie.Rating = updatedMovie.Rating;

            return RedirectToAction(nameof(Index));
        }

        // GET: Movies/Delete/5
        public IActionResult Delete(int id)
        {
            var movie = movies.FirstOrDefault(m => m.Id == id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        // POST: Movies/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var movie = movies.FirstOrDefault(m => m.Id == id);
            if (movie != null)
                movies.Remove(movie);
            return RedirectToAction(nameof(Index));
        }
    }
}
