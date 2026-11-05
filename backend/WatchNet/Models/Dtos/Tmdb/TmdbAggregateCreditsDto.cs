namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbAggregateCreditsDto
{
    public int? Id { get; init; } = null;

    public List<TmdbCastMemberDto> Cast { get; init; } = [];

    public List<TmdbCrewMemberDto> Crew { get; init; } = [];
}
