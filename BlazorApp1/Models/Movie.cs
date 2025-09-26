namespace BlazorApp1.Models;

public class Movie
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int Duration { get; set; }
    public string Genre { get; set; } = string.Empty;
    public string Rating { get; set; } = string.Empty;
    public string PosterUrl { get; set; } = string.Empty;
}