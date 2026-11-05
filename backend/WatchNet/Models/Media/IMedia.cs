namespace WatchNet.Models.Media;

public interface IMedia
{
        int TmdbId { get; set; }
        string? ImdbId { get; set; }
        string? Title { get; set; }
        string? OriginalTitle { get; set; }
        string? PosterPath { get; set; }
        DateOnly ReleaseDate { get; set; }

        static abstract string MediaType { get; set; }
}

//Dostosować do klasy profilu