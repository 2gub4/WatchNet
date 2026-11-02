namespace WatchNet.Models.Dtos;

public interface ITmdbMediaDto
{
    int TmdbId { get; }
    string? ImdbId { get; }
    string? Title { get; }
    string? OriginalTitle { get; }
    string? PosterPath { get; }
    DateOnly ReleaseDate { get; }

    static abstract string MediaType { get; }
}
