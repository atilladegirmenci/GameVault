using GameDBWebApi.DTOs.Game;
using GameDBWebApi.DTOs;
using GameDBWebApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GameDBWebApi.Controllers
{
    [ApiController]
    [Route("api/games")]
    public class GameController : ControllerBase
    {
        private readonly IGameService _gameService;

        public GameController(IGameService gameService)
        {
            _gameService = gameService;
        }

        [Authorize]
        [HttpPut("{catalogId:int}/status")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateGameStatus(
            [FromRoute] int catalogId,
            [FromBody] UpsertGameStatusDto request,
            CancellationToken cancellationToken)
        {
            if (catalogId <= 0)
            {
                return BadRequest(new { message = "Catalog ID must be greater than 0." });
            }

            var currentUserId = GetCurrentUserId();

            await _gameService.UpsertGameStatusAsync(currentUserId, catalogId, request, cancellationToken);

            return Ok(new { message = $"Game status updated successfully to '{request.Status}'" });
        }

        [Authorize]
        [HttpDelete("{catalogId:int}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RemoveGameFromLibrary(
            [FromRoute] int catalogId,
            CancellationToken cancellationToken)
        {
            if (catalogId <= 0)
            {
                return BadRequest(new { message = "Catalog ID must be greater than 0." });
            }

            var currentUserId = GetCurrentUserId();
            await _gameService.RemoveGameFromLibraryAsync(currentUserId, catalogId, cancellationToken);

            return NoContent();
        }

        [Authorize]
        [HttpGet("my-games")]
        [ProducesResponseType(typeof(PaginatedList<GameCardDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUserGames(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var currentUserId = GetCurrentUserId();

            if (pageSize < 1) pageSize = 10;
            if (pageSize > 40) pageSize = 40;
            if (page < 1) page = 1;

            var userGames = await _gameService.GetUserGamesAsync(currentUserId, page, pageSize, cancellationToken);
            return Ok(userGames);
        }

        [AllowAnonymous]
        [HttpGet("feed")]
        [ProducesResponseType(typeof(PaginatedList<GameCardDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetGameFeed(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery(Name = "ordering")] GameFeedOrdering ordering = GameFeedOrdering.Newest,
            [FromQuery] SortDirection direction = SortDirection.Descending,
            [FromQuery] GameCatalogFilter? filter = null,
            CancellationToken cancellationToken = default)
        {
            int? userId = GetOptionalUserId();

            if (pageSize < 1) pageSize = 10;
            if (pageSize > 40) pageSize = 40;
            if (page < 1) page = 1;
            var feed = await _gameService.GetGameFeedAsync(
                userId,
                page,
                pageSize,
                ordering,
                direction,
                filter,
                cancellationToken);

            return Ok(feed);
        }

        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(typeof(PaginatedList<GameCardDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> SearchGameByTitle(
            [FromQuery(Name = "search")] string keyword,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] GameCatalogFilter? filter = null,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Keyword cannot be null or empty" });
            }

            if (pageSize < 1) pageSize = 10;
            if (pageSize > 40) pageSize = 40;
            if (page < 1) page = 1;

            int? userId = GetOptionalUserId();
            var searchResults = await _gameService.SearchGamesAsync(
                userId,
                page,
                pageSize,
                keyword,
                filter,
                cancellationToken);

            return Ok(searchResults);
        }

        [AllowAnonymous]
        [HttpGet("genres")]
        [ProducesResponseType(typeof(IReadOnlyList<GameCatalogOptionDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetGenres(CancellationToken cancellationToken) =>
            Ok(await _gameService.GetGenresAsync(cancellationToken));

        [AllowAnonymous]
        [HttpGet("themes")]
        [ProducesResponseType(typeof(IReadOnlyList<GameCatalogOptionDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetThemes(CancellationToken cancellationToken) =>
            Ok(await _gameService.GetThemesAsync(cancellationToken));

        [AllowAnonymous]
        [HttpGet("platforms")]
        [ProducesResponseType(typeof(IReadOnlyList<GameCatalogOptionDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPlatforms(CancellationToken cancellationToken) =>
            Ok(await _gameService.GetPlatformsAsync(cancellationToken));

        [AllowAnonymous]
        [HttpGet("{catalogId}")]
        [ProducesResponseType(typeof(GameDetailsResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetGameDetails(
            [FromRoute] int catalogId,
            CancellationToken cancellationToken)
        {
            int? userId = GetOptionalUserId();

            var game = await _gameService.GetGameDetailsAsync(userId, catalogId, cancellationToken);

            return Ok(game);
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId) || userId <= 0)
            {
                throw new UnauthorizedAccessException("User not found or not authorized.");
            }

            return userId;
        }


        private int? GetOptionalUserId()
        {
            if (User?.Identity?.IsAuthenticated == true)
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out int parsedId))
                {
                    return parsedId;
                }
            }
            return null;
        }

    }
}
