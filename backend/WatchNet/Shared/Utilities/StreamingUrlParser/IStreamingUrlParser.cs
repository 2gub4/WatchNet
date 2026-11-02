namespace WatchNet.Shared.Utilities.StreamingUrlParser;

public interface IStreamingUrlParser
{
    public string ParseStreamingUrl(string mediaType, string title, string tmdbId);
}
