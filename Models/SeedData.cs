using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Data;
using System;
using System.Linq;

namespace MvcMovie.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new MvcMovieContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<MvcMovieContext>>()))
        {
            // Seed movies
            if (!context.Movie.Any())
            {
                context.Movie.AddRange(
                    new Movie
                    {
                        Title = "When Harry Met Sally",
                        ReleaseDate = DateTime.Parse("1989-2-12"),
                        Genre = "Romantic Comedy",
                        Rating = "R",
                        Price = 7.99M
                    },
                    new Movie
                    {
                        Title = "Ghostbusters",
                        ReleaseDate = DateTime.Parse("1984-3-13"),
                        Genre = "Comedy",
                        Rating = "PG",
                        Price = 8.99M
                    },
                    new Movie
                    {
                        Title = "Ghostbusters 2",
                        ReleaseDate = DateTime.Parse("1986-2-23"),
                        Genre = "Comedy",
                        Rating = "PG",
                        Price = 9.99M
                    },
                    new Movie
                    {
                        Title = "Rio Bravo",
                        ReleaseDate = DateTime.Parse("1959-4-15"),
                        Genre = "Western",
                        Rating = "PG",
                        Price = 3.99M
                    },
                    new Movie
                    {
                        Title = "Alien",
                        ReleaseDate = DateTime.Parse("1979-5-25"),
                        Genre = "Horror",
                        Rating = "R",
                        Price = 12.99M
                    },
                    new Movie
                    {
                        Title = "The Shining",
                        ReleaseDate = DateTime.Parse("1980-5-23"),
                        Genre = "Horror",
                        Rating = "R",
                        Price = 11.99M
                    },
                    new Movie
                    {
                        Title = "Scream",
                        ReleaseDate = DateTime.Parse("1996-12-20"),
                        Genre = "Horror",
                        Rating = "R",
                        Price = 10.99M
                    },
                    new Movie
                    {
                        Title = "Top Gun",
                        ReleaseDate = DateTime.Parse("1986-5-16"),
                        Genre = "Action",
                        Rating = "PG",
                        Price = 8.99M
                    },
                    new Movie
                    {
                        Title = "Die Hard",
                        ReleaseDate = DateTime.Parse("1988-7-15"),
                        Genre = "Action",
                        Rating = "R",
                        Price = 9.99M
                    },
                    new Movie
                    {
                        Title = "Airplane!",
                        ReleaseDate = DateTime.Parse("1980-7-2"),
                        Genre = "Comedy",
                        Rating = "PG",
                        Price = 7.99M
                    },
                    new Movie
                    {
                        Title = "Superbad",
                        ReleaseDate = DateTime.Parse("2007-8-17"),
                        Genre = "Comedy",
                        Rating = "R",
                        Price = 8.99M
                    },
                    new Movie
                    {
                        Title = "The Grand Budapest Hotel",
                        ReleaseDate = DateTime.Parse("2014-3-28"),
                        Genre = "Comedy",
                        Rating = "R",
                        Price = 9.99M
                    },
                    new Movie
                    {
                        Title = "The Dark Knight",
                        ReleaseDate = DateTime.Parse("2008-7-18"),
                        Genre = "Action",
                        Rating = "PG-13",
                        Price = 9.99M
                    },
                    new Movie
                    {
                        Title = "Mad Max",
                        ReleaseDate = DateTime.Parse("1979-4-12"),
                        Genre = "Action",
                        Rating = "R",
                        Price = 8.99M
                    },
                    new Movie
                    {
                        Title = "Terminator",
                        ReleaseDate = DateTime.Parse("1984-10-26"),
                        Genre = "Horror",
                        Rating = "R",
                        Price = 8.99M
                    },
                    new Movie
                    {
                        Title = "Terminator 2: Judgment Day",
                        ReleaseDate = DateTime.Parse("1991-7-3"),
                        Genre = "Action",
                        Rating = "R",
                        Price = 9.99M
                    },
                    new Movie
                    {
                        Title = "Halloween",
                        ReleaseDate = DateTime.Parse("1978-10-25"),
                        Genre = "Horror",
                        Rating = "R",
                        Price = 9.99M
                    },
                    new Movie
                    {
                        Title = "The Exorcist",
                        ReleaseDate = DateTime.Parse("1973-12-26"),
                        Genre = "Horror",
                        Rating = "R",
                        Price = 9.99M
                    },
                    new Movie
                    {
                        Title = "X",
                        ReleaseDate = DateTime.Parse("2022-3-18"),
                        Genre = "Horror",
                        Rating = "R",
                        Price = 9.99M
                    },
                    new Movie
                    {
                        Title = "John Wick",
                        ReleaseDate = DateTime.Parse("2014-10-24"),
                        Genre = "Action",
                        Rating = "R",
                        Price = 9.99M
                    },
                    new Movie
                    {
                        Title = "Speed",
                        ReleaseDate = DateTime.Parse("1994-6-10"),
                        Genre = "Action",
                        Rating = "R",
                        Price = 8.99M
                    }
                );

                context.SaveChanges();
            }

            // Seed users
            if (!context.AppUser.Any())
            {
                context.AppUser.AddRange(
                    new AppUser { Name = "Meg" },
                    new AppUser { Name = "Ian" },
                    new AppUser { Name = "Kaylin" }
                );

                context.SaveChanges();
            }

            if (!context.UserRating.Any())
            {
                var meg = context.AppUser.First(u => u.Name == "Meg");
                var ian = context.AppUser.First(u => u.Name == "Ian");
                var kaylin = context.AppUser.First(u => u.Name == "Kaylin");

                // Horror movies
                var alien = context.Movie.First(m => m.Title == "Alien");
                var exorcist = context.Movie.First(m => m.Title == "The Exorcist");
                var halloween = context.Movie.First(m => m.Title == "Halloween");
                var scream = context.Movie.First(m => m.Title == "Scream");
                var shining = context.Movie.First(m => m.Title == "The Shining");
                var terminator = context.Movie.First(m => m.Title == "Terminator");
                var xMovie = context.Movie.First(m => m.Title == "X");
                
                // Action movies
                var darkKnight = context.Movie.First(m => m.Title == "The Dark Knight");
                var dieHard = context.Movie.First(m => m.Title == "Die Hard");
                var madMax = context.Movie.First(m => m.Title == "Mad Max");
                var johnWick = context.Movie.First(m => m.Title == "John Wick");
                var speed = context.Movie.First(m => m.Title == "Speed");
                var terminator2 = context.Movie.First(m => m.Title == "Terminator 2: Judgment Day");
                var topGun = context.Movie.First(m => m.Title == "Top Gun");
                
                // Comedy movies
                var airplane = context.Movie.First(m => m.Title == "Airplane!");
                var ghostbusters = context.Movie.First(m => m.Title == "Ghostbusters");
                var ghostbusters2 = context.Movie.First(m => m.Title == "Ghostbusters 2");
                var grandBudapest = context.Movie.First(m => m.Title == "The Grand Budapest Hotel");
                var superbad = context.Movie.First(m => m.Title == "Superbad");
                
                context.UserRating.AddRange(

                    // Meg likes Horror
                    new UserRating { UserId = meg.Id, MovieId = alien.Id, Stars = 5 },
                    new UserRating { UserId = meg.Id, MovieId = shining.Id, Stars = 4 },
                    new UserRating { UserId = meg.Id, MovieId = topGun.Id, Stars = 2 },
                    new UserRating { UserId = meg.Id, MovieId = terminator.Id, Stars = 5 },
                    new UserRating { UserId = meg.Id, MovieId = halloween.Id, Stars = 5 },
                    new UserRating { UserId = meg.Id, MovieId = darkKnight.Id, Stars = 5 },
                    new UserRating { UserId = meg.Id, MovieId = grandBudapest.Id, Stars = 5 },
                    new UserRating { UserId = meg.Id, MovieId = johnWick.Id, Stars = 4 },
                    new UserRating { UserId = meg.Id, MovieId = speed.Id, Stars = 5 },

                    // Ian likes Action
                    new UserRating { UserId = ian.Id, MovieId = topGun.Id, Stars = 5 },
                    new UserRating { UserId = ian.Id, MovieId = dieHard.Id, Stars = 4 },
                    new UserRating { UserId = ian.Id, MovieId = alien.Id, Stars = 2 },
                    new UserRating { UserId = ian.Id, MovieId = madMax.Id, Stars = 5 },
                    new UserRating { UserId = ian.Id, MovieId = scream.Id, Stars = 4 },
                    new UserRating { UserId = ian.Id, MovieId = exorcist.Id, Stars = 5 },
                    new UserRating { UserId = ian.Id, MovieId = xMovie.Id, Stars = 4 },
                    new UserRating { UserId = ian.Id, MovieId = superbad.Id, Stars = 3 },
                    new UserRating { UserId = ian.Id, MovieId = darkKnight.Id, Stars = 5 },
                    new UserRating { UserId = ian.Id, MovieId = terminator2.Id, Stars = 5 },

                    // Kaylin likes Comedy
                    new UserRating { UserId = kaylin.Id, MovieId = ghostbusters.Id, Stars = 5 },
                    new UserRating { UserId = kaylin.Id, MovieId = ghostbusters2.Id, Stars = 4 },
                    new UserRating { UserId = kaylin.Id, MovieId = airplane.Id, Stars = 4 },
                    new UserRating { UserId = kaylin.Id, MovieId = scream.Id, Stars = 5 },
                    new UserRating { UserId = kaylin.Id, MovieId = exorcist.Id, Stars = 4 },
                    new UserRating { UserId = kaylin.Id, MovieId = darkKnight.Id, Stars = 4 },
                    new UserRating { UserId = kaylin.Id, MovieId = johnWick.Id, Stars = 5 },
                    new UserRating { UserId = kaylin.Id, MovieId = speed.Id, Stars = 3 }
                );

                context.SaveChanges();
            }
        }
    }
}