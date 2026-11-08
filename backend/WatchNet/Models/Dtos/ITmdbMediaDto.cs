namespace WatchNet.Models.Dtos;

public interface ITmdbMediaDto
{
    int TmdbId { get; }
    string? ImdbId { get; }

    static abstract string MediaType { get; }
    static abstract string AppendToResponseOptions { get; }
}
