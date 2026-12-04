using GameDBWebApi.DTOs.Game;
using GameDBWebApi.Entites;

namespace GameDBWebApi.Services
{
    public interface IGameCatalogService
    {
        Task<Game?> GetGameByCatalogIdAsync(int catalogId, CancellationToken cancellationToken);
        Task<GameDetailsResponseDto> GetGameDetailsByCatalogIdAsync(int catalogId, CancellationToken cancellationToken);
        Task<IReadOnlyList<GameCatalogOptionDto>> GetGenresAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<GameCatalogOptionDto>> GetThemesAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<GameCatalogOptionDto>> GetPlatformsAsync(CancellationToken cancellationToken);
        Task<PaginatedFeedResponse> GetGamesByCatalogAsync(
            int page,
            int pageSize,
            string? keyword,
            GameFeedOrdering ordering,
            SortDirection direction,
            GameCatalogFilter? filter,
            CancellationToken cancellationToken);


    }
}
