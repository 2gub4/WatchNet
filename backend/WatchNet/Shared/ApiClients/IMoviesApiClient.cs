namespace WatchNet.Shared.ApiClients;

public interface IMoviesApiClient<T>
{
    public Task<string> GetMediaDetailsAsync(T id);
}
