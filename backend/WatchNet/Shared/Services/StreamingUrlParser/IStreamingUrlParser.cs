namespace WatchNet.Shared.Services.StreamingUrlParser;

public interface IStreamingUrlParser
{
    string ParseStreamingUrl(string mediaType, string title, int tmdbId);
}
