namespace GameDBWebApi.Services;

using GameDBWebApi.DTOs;
using GameDBWebApi.DTOs.Game;
using GameDBWebApi.Entites;

public interface IGameService
{
    Task UpsertGameStatusAsync(int userId, int catalogId, UpsertGameStatusDto request, CancellationToken cancellationToken);
    Task<GameDetailsResponseDto> GetGameDetailsAsync(int? userId, int catalogId, CancellationToken cancellationToken);
    Task<IReadOnlyList<GameCatalogOptionDto>> GetGenresAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<GameCatalogOptionDto>> GetThemesAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<GameCatalogOptionDto>> GetPlatformsAsync(CancellationToken cancellationToken);
    Task RemoveGameFromLibraryAsync(int userId, int catalogId, CancellationToken cancellationToken);
    Task<PaginatedList<GameCardDto>> GetGameFeedAsync(
        int? userId,
        int page,
        int pageSize,
        GameFeedOrdering ordering,
        SortDirection direction,
        GameCatalogFilter? filter,
        CancellationToken cancellationToken);
    Task<PaginatedList<GameCardDto>> SearchGamesAsync(
        int? userId,
        int page,
        int pageSize,
        string keyword,
        GameCatalogFilter? filter,
        CancellationToken cancellationToken);
    Task<PaginatedList<GameCardDto>> GetUserGamesAsync(
        int userId,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
}
