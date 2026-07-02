using AutoMapper;
using LinkUpPro.Application.DTOs.Battleship;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Enums;
using LinkUpPro.Domain.Interfaces;

namespace LinkUpPro.Application.Services
{
    public class BattleshipService(
        IUnitOfWork unitOfWork,
        IGameRepository gameRepository,
        IFriendshipRepository friendshipRepository,
        IGenericRepository<Ship, Guid> shipRepository,
        IGenericRepository<Attack, Guid> attackRepository,
        IMapper mapper) : IBattleshipService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IGameRepository _gameRepository = gameRepository;
        private readonly IFriendshipRepository _friendshipRepository = friendshipRepository;
        private readonly IGenericRepository<Ship, Guid> _shipRepository = shipRepository;
        private readonly IGenericRepository<Attack, Guid> _attackRepository = attackRepository;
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
                    Message = "La partida ya no está en la fase de posicionamiento de barcos."
                };

            if (!IsPlayerInGame(game, dto.PlayerId))
                return new OperationResultDto
                {
                    IsSuccess = false,
                    Message = "No perteneces a esta partida."
                };

            int alreadyPlacedCount = game.Ships.Count(s =>
                s.PlayerId == dto.PlayerId &&
                s.Size == dto.Size &&
                s.IsPlaced);

            int allowedQuota = RequiredShipSizes.Count(size => size == dto.Size);

            if (allowedQuota == 0)
                return new OperationResultDto { IsSuccess = false, Message = $"El barco de {dto.Size} posiciones no es válido para esta partida." };

            if (alreadyPlacedCount >= allowedQuota)
                return new OperationResultDto
                {
                    IsSuccess = false,
                    Message = $"Ya posicionaste todos los barcos de {dto.Size} posiciones permitidos."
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
                        Message = "La posición y dirección seleccionadas hacen que el barco quede fuera del tablero."
                    };
                }
                if (occupiedPositions.Any(op => op.Row == pos.Row && op.Column == pos.Column))
                {
                    return new OperationResultDto
                    {
                        IsSuccess = false,
                        Message = "La posición y dirección seleccionadas hacen que el barco quede encima de otro barco."
                    };
                }
            }

            var shipId = Guid.NewGuid();

            var newShip = new Ship
            {
                Id = shipId,
                GameId = game.Id,
                PlayerId = dto.PlayerId,
                Size = dto.Size,
                IsPlaced = true,
                IsSunk = false
            };

            foreach (var pos in positions)
            {
                newShip.Positions.Add(new ShipPosition
                {
                    Id = Guid.NewGuid(),
                    GameId = game.Id,
                    ShipId = shipId,
                    PlayerId = dto.PlayerId,
                    Row = pos.Row,
                    Column = pos.Column,
                    IsHit = false
                });
            }

            game.Ships.Add(newShip);
            // Explicitly track as Added: newShip.Id is already a concrete Guid, so EF's
            // relationship-fixup-only discovery (via game.Ships.Add) would otherwise treat it
            // as an existing row and issue an UPDATE instead of an INSERT.
            await _shipRepository.AddAsync(newShip);

            int creatorShipsCount = game.Ships.Count(s => s.PlayerId == game.CreatorId && s.IsPlaced);
            int opponentShipsCount = game.Ships.Count(s => s.PlayerId == game.OpponentId && s.IsPlaced);

            if (creatorShipsCount == 5 && opponentShipsCount == 5)
            {
                game.Status = GameStatus.InBattle;
                game.CurrentTurnPlayerId = game.CreatorId;
                game.TurnStartedAt = DateTime.UtcNow;
            }

            await _unitOfWork.CompleteAsync();

            return new OperationResultDto
            {
                IsSuccess = true,
                Message = "El barco fue posicionado correctamente."
            };
        }
        public async Task<AttackResultDto> AttackAsync(AttackCellDto dto)
        {
            var game = await _gameRepository.GetGameWithDetailsAsync(dto.GameId);

            if (game is null) return new AttackResultDto
            {
                IsSuccess = false,
                Message = "La partida no existe.",
                Row = dto.Row,
                Column = dto.Column
            };

            if (!IsPlayerInGame(game, dto.AttackerId)) return new AttackResultDto
            {
                IsSuccess = false,
                Message = "No perteneces a esta partida.",
                Row = dto.Row,
                Column = dto.Column
            };

            var afkResult = CheckInactivityCore(game);

            if (afkResult.GameFinished)
            {
                return new AttackResultDto
                {
                    IsSuccess = false,
                    Message = afkResult.Message,
                    GameFinished = true,
                    WinnerId = afkResult.WinnerId,
                    Row = dto.Row,
                    Column = dto.Column
                };
            }
            else if (!afkResult.IsSuccess)
            {
                return new AttackResultDto
                {
                    IsSuccess = false,
                    Message = afkResult.Message,
                    Row = dto.Row,
                    Column = dto.Column
                };
            }

            if (game.Status != GameStatus.InBattle)
                return new AttackResultDto
                {
                    IsSuccess = false,
                    Message = "La partida aún no está en fase de ataque.",
                    Row = dto.Row,
                    Column = dto.Column
                };

            if (game.CurrentTurnPlayerId != dto.AttackerId)
                return new AttackResultDto
                {
                    IsSuccess = false,
                    Message = "No es tu turno de atacar.",
                    Row = dto.Row,
                    Column = dto.Column
                };

            if (!IsInsideBoard(dto.Row, dto.Column))
                return new AttackResultDto
                {
                    IsSuccess = false,
                    Message = "La celda seleccionada está fuera del tablero.",
                    Row = dto.Row,
                    Column = dto.Column
                };

            var alreadyAttacked = game.Attacks.Any(a =>
                a.AttackerId == dto.AttackerId &&
                a.Row == dto.Row &&
                a.Column == dto.Column);

            if (alreadyAttacked)
            {
                return new AttackResultDto
                {
                    IsSuccess = false,
                    Message = "Ya realizaste un ataque en esa celda.",
                    Row = dto.Row,
                    Column = dto.Column
                };
            }

            var opponentId = GetOpponentId(game, dto.AttackerId);

            var targetPosition = game.Ships
                .Where(s => s.PlayerId == opponentId)
                .SelectMany(s => s.Positions)
                .FirstOrDefault(p =>
                    p.Row == dto.Row &&
                     p.Column == dto.Column);

            bool isHit = targetPosition is not null;

            var attack = new Attack
            {
                Id = Guid.NewGuid(),
                GameId = game.Id,
                AttackerId = dto.AttackerId,
                Row = dto.Row,
                Column = dto.Column,
                Result = isHit ? AttackResult.Hit : AttackResult.Miss
            };

            game.Attacks.Add(attack);
            // Same fixup pitfall as PlaceShipAsync: attack.Id is already a concrete Guid, so it
            // must be tracked as Added explicitly instead of relying on navigation fixup alone.
            await _attackRepository.AddAsync(attack);
            var gameFinished = false;
            string? winnerId = null;
            bool isShipSunk = false;
            int? sunkShipSize = null;

            if (isHit)
            {
                targetPosition!.IsHit = true;

                var targetShip = game.Ships.First(s => s.Id == targetPosition.ShipId);
                targetShip.IsSunk = targetShip.Positions.All(p => p.IsHit);
                isShipSunk = targetShip.IsSunk;
                sunkShipSize = targetShip.Size;

                bool allOpponentShipsSunk = game.Ships
                    .Where(s => s.PlayerId == opponentId && s.IsPlaced)
                    .All(s => s.IsSunk);

                if (allOpponentShipsSunk)
                {
                    game.Status = GameStatus.Won;
                    winnerId = dto.AttackerId;
                    game.WinnerId = winnerId;
                    game.FinishedAt = DateTime.UtcNow;
                    game.CurrentTurnPlayerId = string.Empty;
                    game.TurnStartedAt = null;
                    gameFinished = true;
                }
            }

            if (!gameFinished)
            {
                game.CurrentTurnPlayerId = opponentId;
                game.TurnStartedAt = DateTime.UtcNow;
            }

            // No-op - entity is already tracked by EF Core
            await _unitOfWork.CompleteAsync();

            return new AttackResultDto
            {
                IsSuccess = true,
                Message = gameFinished
                    ? "Has hundido todos los barcos del oponente. Ganaste la partida."
                    : isShipSunk 
                        ? $"Ataque acertado. ¡Has hundido un barco de {sunkShipSize} posiciones!" 
                        : isHit ? "Ataque acertado. La celda se marcó como impacto." : "Ataque fallido. La celda se marcó como agua.",
                IsHit = isHit,
                GameFinished = gameFinished,
                IsShipSunk = isShipSunk,
                SunkShipSize = sunkShipSize,
                WinnerId = winnerId,
                Row = dto.Row,
                Column = dto.Column
            };
        }

        public async Task<OperationResultDto> CheckInactivityAsync(Guid gameId)
        {
            var game = await _gameRepository.GetGameWithDetailsAsync(gameId);

            if (game is null)
                return new OperationResultDto
                {
                    IsSuccess = false,
                    Message = "La partida no existe."
                };

            var result = CheckInactivityCore(game);

            // Si el core marcó la partida como abandonada, persistir el cambio.
            if (result.GameFinished)
                await _unitOfWork.CompleteAsync();

            return result;
        }

        /// <summary>
        /// Evalúa la inactividad de 48 h sobre un objeto Game ya cargado en memoria.
        /// No realiza ninguna query adicional ni llama a SaveChanges.
        /// Usado internamente por AttackAsync para evitar cargar el juego dos veces.
        /// </summary>
        private OperationResultDto CheckInactivityCore(Game game)
        {
            if (game.Status != GameStatus.InBattle)
                return new OperationResultDto
                {
                    IsSuccess = true,
                    Message = "La partida no está en fase de ataque; no hay abandono por inactividad que aplicar."
                };

            if (game.TurnStartedAt is null)
                return new OperationResultDto
                {
                    IsSuccess = false,
                    Message = "La partida no tiene un turno activo registrado."
                };

            if (!IsPlayerInGame(game, game.CurrentTurnPlayerId))
                return new OperationResultDto
                {
                    IsSuccess = false,
                    Message = "El turno actual no pertenece a un jugador de la partida."
                };

            var elapsedTime = DateTime.UtcNow - game.TurnStartedAt.Value;

            if (elapsedTime < TimeSpan.FromHours(48))
                return new OperationResultDto
                {
                    IsSuccess = true,
                    Message = "La partida sigue activa."
                };

            var inactivePlayerId = game.CurrentTurnPlayerId;
            var winnerId = GetOpponentId(game, inactivePlayerId);

            // Mutamos el objeto en memoria; el llamador decide cuándo persistir.
            game.Status = GameStatus.Abandoned;
            game.WinnerId = winnerId;
            game.FinishedAt = DateTime.UtcNow;
            game.CurrentTurnPlayerId = string.Empty;
            game.TurnStartedAt = null;

            return new OperationResultDto
            {
                IsSuccess = true,
                Message = "La partida finalizó por abandono. Transcurrieron 48 horas sin realizar un ataque válido.",
                GameFinished = true,
                WinnerId = winnerId
            };
        }

        public async Task<OperationResultDto<GameSummaryDto>> CreateGameAsync(CreateGameDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CreatorId) || string.IsNullOrWhiteSpace(dto.OpponentId))
            {
                return new OperationResultDto<GameSummaryDto>
                {
                    IsSuccess = false,
                    Message = "Debes seleccionar un amigo para iniciar la partida."
                };
            }

            if (dto.CreatorId == dto.OpponentId)
            {
                return new OperationResultDto<GameSummaryDto>
                {
                    IsSuccess = false,
                    Message = "No puedes iniciar una partida contigo mismo."
                };
            }

            var areFriends = await _friendshipRepository.AreFriendsActiveAsync(dto.CreatorId, dto.OpponentId);
            if (!areFriends)
            {
                return new OperationResultDto<GameSummaryDto>
                {
                    IsSuccess = false,
                    Message = "Solo puedes iniciar partidas con amigos activos."
                };
            }

            var hasActiveGame = await _gameRepository.HasActiveGameBetweenUsersAsync(dto.CreatorId, dto.OpponentId);
            if (hasActiveGame)
            {
                return new OperationResultDto<GameSummaryDto>
                {
                    IsSuccess = false,
                    Message = "Ya existe una partida activa con este amigo."
                };
            }

            var game = new Game
            {
                Id = Guid.NewGuid(),
                CreatorId = dto.CreatorId,
                OpponentId = dto.OpponentId,
                Status = GameStatus.SettingUp,
                CurrentTurnPlayerId = string.Empty,
                TurnStartedAt = null,
                WinnerId = null,
                FinishedAt = null
            };

            await _gameRepository.AddAsync(game);
            await _unitOfWork.CompleteAsync();

            var createdGame = await _gameRepository.GetGameWithDetailsAsync(game.Id);

            if (createdGame is null)
            {
                return new OperationResultDto<GameSummaryDto>
                {
                    IsSuccess = false,
                    Message = "La partida fue creada, pero no se pudo cargar su información."
                };
            }

            return new OperationResultDto<GameSummaryDto>
            {
                IsSuccess = true,
                Message = "La partida fue iniciada correctamente.",
                Data = _mapper.Map<GameSummaryDto>(createdGame)
            };

        }

        public async Task<List<GameSummaryDto>> GetActiveGamesAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return new List<GameSummaryDto>();

            var games = await _gameRepository.GetActiveGamesForUserAsync(userId);
            return _mapper.Map<List<GameSummaryDto>>(games);
        }

        public async Task<GameDetailsDto?> GetGameDetailsAsync(Guid gameId, string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return null;

            var game = await _gameRepository.GetGameWithDetailsAsync(gameId);

            if (game is null || !IsPlayerInGame(game, userId))
                return null;

            var opponentId = GetOpponentId(game, userId);
            var details = _mapper.Map<GameDetailsDto>(game);

            details.IsSettingUp = game.Status == GameStatus.SettingUp;
            details.IsInBattle = game.Status == GameStatus.InBattle;
            details.IsFinished = IsFinished(game);
            details.CurrentUserHasPlacedAllShips = HasPlacedFullFleet(game, userId);
            details.OpponentHasPlacedAllShips = HasPlacedFullFleet(game, opponentId);
            details.CurrentUserPlacedShipSizes = game.Ships
                .Where(s => s.PlayerId == userId && s.IsPlaced)
                .Select(s => s.Size)
                .ToList();
            details.CurrentUserPendingShips = BuildPendingShips(details.CurrentUserPlacedShipSizes);
            details.OwnBoard = BuildBoard(game, boardOwnerId: userId, revealShips: true);
            details.OpponentBoard = BuildBoard(game, boardOwnerId: opponentId, revealShips: false);

            return details;
        }

        public async Task<List<GameSummaryDto>> GetFinishedGamesAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return new List<GameSummaryDto>();

            var games = await _gameRepository.GetGameHistoryForUserAsync(userId);

            return _mapper.Map<List<GameSummaryDto>>(games);
        }
        public async Task<OperationResultDto> SurrenderAsync(Guid gameId, string playerId)
        {
            var game = await _gameRepository.GetGameWithDetailsAsync(gameId);

            if (game is null)
                return new OperationResultDto
                {
                    IsSuccess = false,
                    Message = "La partida no existe."
                };

            if (!IsPlayerInGame(game, playerId))
            {
                return new OperationResultDto
                {
                    IsSuccess = false,
                    Message = "No perteneces a esta partida."
                };
            }

            if (IsFinished(game))
            {
                return new OperationResultDto
                {
                    IsSuccess = false,
                    Message = "La partida ya finalizó.",
                    GameFinished = true,
                    WinnerId = game.WinnerId
                };
            }

            if (game.Status != GameStatus.InBattle)
                return new OperationResultDto
                {
                    IsSuccess = false,
                    Message = "Solo puedes rendirte durante la fase de combate."
                };

            var winnerId = GetOpponentId(game, playerId);

            game.Status = GameStatus.Surrendered;
            game.WinnerId = winnerId;
            game.FinishedAt = DateTime.UtcNow;
            game.CurrentTurnPlayerId = string.Empty;
            game.TurnStartedAt = null;


            await _unitOfWork.CompleteAsync();

            return new OperationResultDto
            {
                IsSuccess = true,
                Message = "Te rendiste. La partida finalizó y el oponente fue declarado ganador.",
                GameFinished = true,
                WinnerId = winnerId
            };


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

        private static bool IsInsideBoard(int row, int column)
        {
            return row >= 1 &&
                row <= BoardSize &&
                column >= 1 &&
                column <= BoardSize;
        }

        private static string GetOpponentId(Game game, string playerId)
        {
            return game.CreatorId == playerId
                ? game.OpponentId
                : game.CreatorId;
        }

        private static bool IsPlayerInGame(Game game, string playerId)
        {
            return game.CreatorId == playerId ||
                   game.OpponentId == playerId;
        }

        private static bool HasPlacedFullFleet(Game game, string playerId)
        {
            return game.Ships.Count(s => s.PlayerId == playerId && s.IsPlaced) == RequiredShipSizes.Length;
        }

        private static bool IsFinished(Game game)
        {
            return game.Status == GameStatus.Won ||
                   game.Status == GameStatus.Surrendered ||
                   game.Status == GameStatus.Abandoned;
        }

        private static List<PendingShipDto> BuildPendingShips(IReadOnlyCollection<int> placedShipSizes)
        {
            return RequiredShipSizes
                .GroupBy(size => size)
                .Select(group =>
                {
                    var placedCount = placedShipSizes.Count(size => size == group.Key);

                    return new PendingShipDto
                    {
                        Size = group.Key,
                        RemainingCount = group.Count() - placedCount
                    };
                })
                .Where(ship => ship.RemainingCount > 0)
                .ToList();
        }

        private static List<BoardCellDto> BuildBoard(Game game, string boardOwnerId, bool revealShips)
        {
            var attackerId = GetOpponentId(game, boardOwnerId);
            var shipPositions = game.Ships
                .Where(s => s.PlayerId == boardOwnerId)
                .SelectMany(s => s.Positions)
                .ToList();

            var attacks = game.Attacks
                .Where(a => a.AttackerId == attackerId)
                .ToList();

            var board = new List<BoardCellDto>();

            for (int row = 1; row <= BoardSize; row++)
            {
                for (int column = 1; column <= BoardSize; column++)
                {
                    var shipPosition = shipPositions.FirstOrDefault(p =>
                        p.Row == row &&
                        p.Column == column);

                    var attack = attacks.FirstOrDefault(a =>
                        a.Row == row &&
                        a.Column == column);

                    board.Add(new BoardCellDto
                    {
                        Row = row,
                        Column = column,
                        HasShip = revealShips && shipPosition is not null,
                        IsHit = shipPosition?.IsHit ?? false,
                        WasAttacked = attack is not null,
                        AttackResult = attack?.Result.ToString()
                    });
                }
            }

            return board;
        }
        #endregion
    }
}
