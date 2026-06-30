using LinkUpPro.Application.DTOs.Battleship;

namespace LinkUpPro.Application.Interfaces
{
    public interface IBattleshipService
    {
        Task<OperationResultDto<GameSummaryDto>> CreateGameAsync(CreateGameDto dto);
        Task<List<GameSummaryDto>> GetActiveGamesAsync(string userId);
        Task<GameDetailsDto?> GetGameDetailsAsync(Guid gameId, string userId);
        Task<List<GameSummaryDto>> GetFinishedGamesAsync(string userId);
        Task<OperationResultDto> PlaceShipAsync(PlaceShipDto dto);
        Task<AttackResultDto> AttackAsync(AttackCellDto dto);
        Task<OperationResultDto> SurrenderAsync(Guid gameId, string playerId);
        Task<OperationResultDto> CheckInactivityAsync(Guid gameId);
    }
}
