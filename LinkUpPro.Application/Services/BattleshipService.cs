using AutoMapper;
using LinkUpPro.Application.DTOs.Battleship;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Enums;
using LinkUpPro.Domain.Interfaces;

namespace LinkUpPro.Application.Services
{
    public class BattleshipService(IUnitOfWork unitOfWork, IGameRepository gameRepository, IFriendshipRepository friendshipRepository, IMapper mapper) : IBattleshipService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IGameRepository _gameRepository = gameRepository;
        private readonly IFriendshipRepository _friendshipRepository = friendshipRepository;
        private readonly IMapper _mapper = mapper;
        private const int BoardSize = 12;
        private static readonly int[] RequiredShipSizes = [2, 3, 3, 4, 5];

        public async Task<OperationResultDto> PlaceShipAsync(PlaceShipDto dto)
        {
            var game = await _gameRepository.GetGameWithDetailsAsync(dto.GameId);
            if (game is null)
                return new OperationResultDto
                {
                    IsSuccess = false,
                    Message = "La partida no existe."
                };

            if (game.Status != GameStatus.SettingUp)
                return new OperationResultDto
                {
                    IsSuccess = false,
                    Message = "La partida no está en fase de configuración."
                };

            if (!IsPlayerInGame(game, dto.PlayerId))
                return new OperationResultDto
                {
                    IsSuccess = false,
                    Message = "El jugador no pertenece a esta partida."
                };

            int alreadyPlacedCount = game.Ships.Count(s => s.PlayerId == dto.PlayerId && s.Size == dto.Size);
            int allowedQuota = dto.Size switch
            {
                2 => 1,
                3 => 2,
                4 => 1,
                5 => 1,
                _ => 0
            };

            if (allowedQuota == 0)
                return new OperationResultDto { IsSuccess = false, Message = $"Tamaño de barco no válido: {dto.Size}." };

            if (alreadyPlacedCount >= allowedQuota)
                return new OperationResultDto
                {
                    IsSuccess = false,
                    Message = $"Ya has colocado la cantidad máxima permitida de barcos de tamaño {dto.Size}."
                };

            List<(int Row, int Column)> positions;
            try
            {
                positions = CalculatePositions(dto.StartRow, dto.StartColumn, dto.Size, dto.Direction);
            }
            catch (ArgumentException ex)
            {
                return new OperationResultDto { IsSuccess = false, Message = ex.Message };
            }

            var occupiedPositions = game.Ships
                .Where(s => s.PlayerId == dto.PlayerId)
                .SelectMany(s => s.Positions)
                .ToList();

            foreach (var pos in positions)
            {
                if (!IsInsideBoard(pos.Row, pos.Column))
                {
                    return new OperationResultDto
                    {
                        IsSuccess = false,
                        Message = "El barco se sale de los límites del tablero (12x12)."
                    };
                }
                if (occupiedPositions.Any(op => op.Row == pos.Row && op.Column == pos.Column))
                {
                    return new OperationResultDto
                    {
                        IsSuccess = false,
                        Message = "El barco se superpone con otro barco ya colocado."
                    };
                }
            }

            var newShip = _mapper.Map<Ship>(dto);
            foreach (var pos in positions)
            {
                newShip.Positions.Add(new ShipPosition
                {
                    Id = Guid.NewGuid(),
                    GameId = game.Id,
                    ShipId = newShip.Id,
                    PlayerId = dto.PlayerId,
                    Row = pos.Row,
                    Column = pos.Column,
                    IsHit = false
                });
            }

            game.Ships.Add(newShip);

            int creatorShipsCount = game.Ships.Count(s => s.PlayerId == game.CreatorId);
            int opponentShipsCount = game.Ships.Count(s => s.PlayerId == game.OpponentId);

            if (creatorShipsCount == 5 && opponentShipsCount == 5)
            {
                game.Status = GameStatus.InBattle;
                game.CurrentTurnPlayerId = game.CreatorId;
                game.TurnStartedAt = DateTime.UtcNow;
            }

            await _gameRepository.UpdateAsync(game.Id, game);
            await _unitOfWork.CompleteAsync();

            return new OperationResultDto
            {
                IsSuccess = true,
                Message = "Barco posicionado con éxito."
            };
        }
        public Task<AttackResultDto> AttackAsync(AttackCellDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<OperationResultDto> CheckInactivityAsync(Guid gameId)
        {
            throw new NotImplementedException();
        }

        public Task<GameSummaryDto> CreateGameAsync(CreateGameDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<List<GameSummaryDto>> GetActiveGamesAsync(string userId)
        {
            throw new NotImplementedException();
        }

        public Task<GameDetailsDto?> GetGameDetailsAsync(Guid gameId, string userId)
        {
            throw new NotImplementedException();
        }


        public Task<OperationResultDto> SurrenderAsync(Guid gameId, string playerId)
        {
            throw new NotImplementedException();
        }


        #region Helpers
        private List<(int Row, int Column)> CalculatePositions(
            int startRow,
            int startColumn,
            int size,
            string direction)
        {
            var positions = new List<(int Row, int Column)>();

            for (int i = 0; i < size; i++)
            {
                var row = startRow;
                var column = startColumn;

                switch (direction)
                {
                    case "Up":
                        row = startRow - i;
                        break;

                    case "Down":
                        row = startRow + i;
                        break;

                    case "Left":
                        column = startColumn - i;
                        break;

                    case "Right":
                        column = startColumn + i;
                        break;

                    default:
                        throw new ArgumentException("Dirección inválida.");
                }

                positions.Add((row, column));
            }

            return positions;
        }

        private bool IsInsideBoard(int row, int column)
        {
            return row >= 0 &&
                   row < BoardSize &&
                   column >= 0 &&
                   column < BoardSize;
        }

        private string GetOpponentId(Game game, string playerId)
        {
            return game.CreatorId == playerId
                ? game.OpponentId
                : game.CreatorId;
        }

        private bool IsPlayerInGame(Game game, string playerId)
        {
            return game.CreatorId == playerId ||
                   game.OpponentId == playerId;
        }
        #endregion
    }
}