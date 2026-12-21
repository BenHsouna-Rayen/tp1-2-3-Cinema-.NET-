using TP2.Models;
using TP2.Services;

namespace TP2.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TP2.Models;
    public class MovieController : Controller
    {
        // Dependency Injection
        private readonly ApplicationDbContext _db;
        private readonly ReviewService _reviews;
        private readonly RentalService _rentals;
        public MovieController(ApplicationDbContext db,ReviewService reviews,RentalService rentals)
        {
            _db = db;
            _reviews = reviews;
            _rentals = rentals;
        }

        // Load genres for the dropdown list
        private async Task LoadGenres(int? selectedGenreId = null)
        {
            ViewBag.GenreId = new SelectList(
                await _db.Genres.ToListAsync(),
                "Id",
                "Name",
                selectedGenreId
            );
        }

        // GET: Movie
        // Display all movies with their genres
       
            public async Task<IActionResult> Index(string? sortOrder, int page = 1, int pageSize = 5)
            {
                page = Math.Max(1, page);                   // insurance to avoid  illogical sizeq
                pageSize = Math.Clamp(pageSize, 1, 50);

                ViewData["SortOrder"] = sortOrder;
                ViewData["PageSize"] = pageSize;
                ViewData["NameSort"] = string.IsNullOrEmpty(sortOrder) || sortOrder == "name_asc" ? "name_desc" : "name_asc";
                ViewData["GenreSort"] = sortOrder == "genre_asc" ? "genre_desc" : "genre_asc";

                var query = _db.Movies.Include(m => m.Genre).AsNoTracking();

                query = sortOrder switch
                {
                    "name_desc"  => query.OrderByDescending(m => m.Name),
                    "genre_asc"  => query.OrderBy(m => m.Genre!.Name),
                    "genre_desc" => query.OrderByDescending(m => m.Genre!.Name),
                    _            => query.OrderBy(m => m.Name)
                };

                var total = await query.CountAsync();
                var movies = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

                ViewData["Page"] = page;
                ViewData["TotalPages"] = (int)Math.Ceiling(total / (double)pageSize);
                return View(movies);
            }
        

        
        // GET: Movie/Create
        // Display the creation form
        public async Task<IActionResult> Create()
        {
            await LoadGenres();
            return View();
        }

        
        // POST: Movie/Create
        // Save the new movie
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Name,GenreId")] Movie movie)
        {
            if (!ModelState.IsValid)
            {
                await LoadGenres(movie.GenreId); // otherwise it will appear empty
                return View(movie);
            }

            movie.IsAvailable = true;
            _db.Movies.Add(movie);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Movie/Edit/5
        // Display the existing movie information
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var movie = await _db.Movies.FindAsync(id);

            if (movie == null)
                return NotFound();

            await LoadGenres(movie.GenreId);

            return View(movie);
        }

        
        
        
        // POST: Movie/Edit/5
        // Update the movie
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Name,GenreId")] Movie movie)
        {
            if (id != movie.Id)
                return NotFound();

            if (!ModelState.IsValid)
            {
                await LoadGenres(movie.GenreId);
                return View(movie);
            }

            var existing = await _db.Movies.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.Name = movie.Name;
            existing.GenreId = movie.GenreId;
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        
        
        // GET: Movie/Delete/5
        // Display the confirmation page
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var movie = await _db.Movies
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
                return NotFound();

            return View(movie);
        }

        // POST: Movie/Delete/5
        // Actually delete the movie
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _db.Movies.FindAsync(id);

            if (movie != null)
            {
                _db.Movies.Remove(movie);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _db.Movies.Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id);
            if (movie is null) return NotFound();

            ViewBag.Reviews = await _reviews.GetByMovieAsync(id); // from MongoDB
            ViewBag.Customers = new SelectList(await _rentals.GetCustomersAsync(), "Id", "Name");
            return View(movie);                                     // from SQL Server
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int id, int rating, string comment)
        {
            await _reviews.AddAsync(new Review { MovieId = id, Rating = rating, Comment = comment });
            return RedirectToAction(nameof(Details), new { id });
        }
        
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Rent(int id, int customerId)
        {
            var result = await _rentals.RentAsync(id, customerId);

            if (result.Success)
                TempData["RentSuccess"] = "Location effectuée avec succès.";
            else
                TempData["RentError"] = result.Error;

            return RedirectToAction(nameof(Details), new { id });
        }
    }

