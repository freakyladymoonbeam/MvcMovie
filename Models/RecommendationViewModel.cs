namespace MvcMovie.Models;

public class RecommendationViewModel
{
    public string? UserName { get; set; }

    public string? FavoriteGenre { get; set; }

    public List<RecommendedMovie> Recommendations { get; set; }
        = new();
}

public class RecommendedMovie
{
    public string? Title { get; set; }

    public double AverageStars { get; set; }
}