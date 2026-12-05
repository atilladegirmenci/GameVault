namespace GameDBWebApi.DTOs.Game;

public sealed class GameCatalogFilter
{
    public List<int> GenreIds { get; set; } = [];
    public List<int> ThemeIds { get; set; } = [];
    public List<int> PlatformIds { get; set; } = [];
}
