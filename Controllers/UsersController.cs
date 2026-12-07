using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcMovie.Data;
using MvcMovie.Models;

namespace MvcMovie.Controllers;

public class UsersController : Controller
{
    private readonly MvcMovieContext _context;

    public UsersController(MvcMovieContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.AppUser.ToListAsync());
    }

    public async Task<IActionResult> Recommend(int id)
    {
        var user = await _context.AppUser.FindAsync(id);

        if (user == null)
        {
            return NotFound();
        }

        var favoriteGenre = await _context.UserRating
            .Where(r => r.UserId == id)
            .Join(
                _context.Movie,
                rating => rating.MovieId,
                movie => movie.Id,
                (rating, movie) => movie.Genre)
            .GroupBy(g => g)
            .OrderByDescending(g => g.Count())
            .Select(g => g.Key)
            .FirstOrDefaultAsync();

        var ratedMovieIds = await _context.UserRating
            .Where(r => r.UserId == id)
            .Select(r => r.MovieId)
            .ToListAsync();

        var recommendations = await _context.Movie
            .Where(m =>
                m.Genre == favoriteGenre &&
                !ratedMovieIds.Contains(m.Id))
            .Select(m => new RecommendedMovie
            {
                Title = m.Title,
                AverageStars = _context.UserRating
                    .Where(r => r.MovieId == m.Id)
                    .Average(r => (double?)r.Stars) ?? 0
            })
            .OrderByDescending(m => m.AverageStars)
            .Take(2)
            .ToListAsync();

        var vm = new RecommendationViewModel
        {
            UserName = user.Name,
            FavoriteGenre = favoriteGenre,
            Recommendations = recommendations
        };

        return View(vm);
    }
}