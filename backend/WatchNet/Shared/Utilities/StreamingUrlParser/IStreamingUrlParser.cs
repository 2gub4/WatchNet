namespace WatchNet.Shared.Utilities.StreamingUrlParser;

public interface IStreamingUrlParser
{
    string ParseStreamingUrl(string mediaType, string title, int tmdbId);
}
