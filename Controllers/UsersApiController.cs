using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcMovie.Data;
using MvcMovie.Models;

namespace MvcMovie.Controllers;

[Route("api/users")]
[ApiController]
public class UsersApiController : ControllerBase
{
    private readonly MvcMovieContext _context;

    public UsersApiController(MvcMovieContext context)
    {
        _context = context;
    }

    [HttpGet("{id}/recommendations")]
    public async Task<IActionResult> GetRecommendations(int id)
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
            .Select(m => new
            {
                Title = m.Title,
                AverageStars = _context.UserRating
                    .Where(r => r.MovieId == m.Id)
                    .Average(r => (double?)r.Stars) ?? 0
            })
            .OrderByDescending(m => m.AverageStars)
            .Take(2)
            .ToListAsync();

        return Ok(new
        {
            User = user.Name,
            FavoriteGenre = favoriteGenre,
            Recommendations = recommendations
        });
    }
}