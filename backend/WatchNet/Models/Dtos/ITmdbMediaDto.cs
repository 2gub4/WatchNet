using WatchNet.Data.Enums;

namespace WatchNet.Models.Dtos;

public interface ITmdbMediaDto
{
    int TmdbId { get; }
    string? ImdbId { get; }

    static abstract string MediaTypeString { get; }

    static abstract string AppendToResponseOptions { get; }
}
