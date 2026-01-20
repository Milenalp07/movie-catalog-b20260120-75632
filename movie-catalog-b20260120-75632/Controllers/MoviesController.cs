using Microsoft.AspNetCore.Mvc;
using movie_catalog_b20260120_75632.Data; // Add this using directive

namespace movie_catalog_b20260120_75632.Controllers
{
    public class MoviesController : Controller
    {
        private readonly AppDbContext _db;

        public MoviesController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var movies = _db.Movies.ToList();
            return View(movies);
        }
    }
}
