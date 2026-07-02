using System.Security.Claims;
using LinkUpPro.Application.DTOs.Battleship;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Web.ViewModels.Battleship;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Web.Controllers
{
    [Authorize]
    public class BattleshipController(IBattleshipService battleshipService, IFriendshipService friendshipService) : Controller
    {
        private readonly IBattleshipService _battleshipService = battleshipService;
        private readonly IFriendshipService _friendshipService = friendshipService;

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            await RefreshInBattleGamesAsync(userId);

            var activeGames = await _battleshipService.GetActiveGamesAsync(userId);
            var finishedGames = await _battleshipService.GetFinishedGamesAsync(userId);

            var vm = new BattleshipIndexViewModel
            {
                ActiveGames = activeGames.Select(g => MapActiveGame(g, userId)).ToList(),
                FinishedGames = finishedGames.Select(g => MapFinishedGame(g, userId)).ToList(),
                TotalGames = finishedGames.Count,
                WonGames = finishedGames.Count(g => g.WinnerId == userId),
                LostGames = finishedGames.Count(g => g.WinnerId != userId),
                SuccessMessage = TempData["Success"] as string,
                ErrorMessage = TempData["Error"] as string
            };

            return View(vm);
        }

        public async Task<IActionResult> Create(string? search)
        {
            var userId = GetCurrentUserId();
            await RefreshInBattleGamesAsync(userId);

            var vm = await BuildCreateGameViewModelAsync(userId, search);
            vm.SuccessMessage = TempData["Success"] as string;
            vm.ErrorMessage = TempData["Error"] as string;

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateGameViewModel vm)
        {
            var userId = GetCurrentUserId();

            if (!ModelState.IsValid)
            {
                var invalidVm = await BuildCreateGameViewModelAsync(userId, vm.SearchUserName);
                invalidVm.SelectedFriendId = vm.SelectedFriendId;
                invalidVm.ErrorMessage = "Debe seleccionar un usuario para iniciar la partida.";
                return View(invalidVm);
            }

            var result = await _battleshipService.CreateGameAsync(new CreateGameDto
            {
                CreatorId = userId,
                OpponentId = vm.SelectedFriendId!
            });

            if (!result.IsSuccess || result.Data is null)
            {
                TempData["Error"] = result.Message;
                return RedirectToAction(nameof(Create));
            }

            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(SelectShip), new { id = result.Data.Id });
        }

        public async Task<IActionResult> Enter(Guid id)
        {
            var userId = GetCurrentUserId();
            await _battleshipService.CheckInactivityAsync(id);

            var details = await _battleshipService.GetGameDetailsAsync(id, userId);
            if (details is null)
            {
                TempData["Error"] = "No posee permisos para acceder a esta partida.";
                return RedirectToAction(nameof(Index));
            }

            return RedirectToGameStage(details);
        }

        public async Task<IActionResult> SelectShip(Guid id)
        {
            var userId = GetCurrentUserId();
            var details = await _battleshipService.GetGameDetailsAsync(id, userId);

            if (details is null)
            {
                TempData["Error"] = "No posee permisos para acceder a esta partida.";
                return RedirectToAction(nameof(Index));
            }

            if (!details.IsSettingUp)
                return RedirectToGameStage(details);

            if (details.CurrentUserHasPlacedAllShips)
                return RedirectToAction(nameof(Waiting), new { id });

            var vm = new SelectShipViewModel
            {
                GameId = details.Id,
                OpponentName = GetOpponentName(details, userId),
                PendingShips = details.CurrentUserPendingShips.Select(MapPendingShip).ToList(),
                OwnBoard = details.OwnBoard.Select(MapBoardCell).ToList(),
                SuccessMessage = TempData["Success"] as string,
                ErrorMessage = TempData["Error"] as string
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SelectShip(SelectShipViewModel vm)
        {
            if (!ModelState.IsValid || vm.SelectedShipSize is null)
            {
                TempData["Error"] = "Debe seleccionar un barco para posicionar.";
                return RedirectToAction(nameof(SelectShip), new { id = vm.GameId });
            }

            return RedirectToAction(nameof(SelectCell), new { id = vm.GameId, size = vm.SelectedShipSize.Value });
        }

        public async Task<IActionResult> SelectCell(Guid id, int size)
        {
            var userId = GetCurrentUserId();
            var details = await _battleshipService.GetGameDetailsAsync(id, userId);

            if (details is null)
            {
                TempData["Error"] = "No posee permisos para acceder a esta partida.";
                return RedirectToAction(nameof(Index));
            }

            if (!details.IsSettingUp || details.CurrentUserHasPlacedAllShips)
                return RedirectToGameStage(details);

            if (!HasPendingShip(details.CurrentUserPendingShips, size))
            {
                TempData["Error"] = "El barco seleccionado ya no esta disponible para posicionar.";
                return RedirectToAction(nameof(SelectShip), new { id });
            }

            var vm = new SelectCellViewModel
            {
                GameId = details.Id,
                ShipSize = size,
                OpponentName = GetOpponentName(details, userId),
                OwnBoard = details.OwnBoard.Select(MapBoardCell).ToList(),
                ErrorMessage = TempData["Error"] as string
            };

            return View(vm);
        }

        public async Task<IActionResult> PlaceShip(Guid id, int size, int row, int column)
        {
            var userId = GetCurrentUserId();
            var details = await _battleshipService.GetGameDetailsAsync(id, userId);

            if (details is null)
            {
                TempData["Error"] = "No posee permisos para acceder a esta partida.";
                return RedirectToAction(nameof(Index));
            }

            if (!details.IsSettingUp || details.CurrentUserHasPlacedAllShips)
                return RedirectToGameStage(details);

            if (!HasPendingShip(details.CurrentUserPendingShips, size))
            {
                TempData["Error"] = "El barco seleccionado ya no esta disponible para posicionar.";
                return RedirectToAction(nameof(SelectShip), new { id });
            }

            var selectedCell = details.OwnBoard.FirstOrDefault(c => c.Row == row && c.Column == column);
            if (selectedCell is null || selectedCell.HasShip)
            {
                TempData["Error"] = "Debe seleccionar una celda libre dentro del tablero.";
                return RedirectToAction(nameof(SelectCell), new { id, size });
            }

            var vm = BuildPlaceShipViewModel(details, userId, size, row, column);
            vm.ErrorMessage = TempData["Error"] as string;

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceShip(PlaceShipViewModel vm)
        {
            var userId = GetCurrentUserId();

            if (!ModelState.IsValid)
            {
                var gameDetails = await _battleshipService.GetGameDetailsAsync(vm.GameId, userId);
                if (gameDetails is null)
                {
                    TempData["Error"] = "No posee permisos para acceder a esta partida.";
                    return RedirectToAction(nameof(Index));
                }

                var invalidVm = BuildPlaceShipViewModel(gameDetails, userId, vm.ShipSize, vm.StartRow, vm.StartColumn);
                invalidVm.Direction = vm.Direction;
                invalidVm.ErrorMessage = "Debe completar correctamente la direccion del barco.";
                return View(invalidVm);
            }

            var result = await _battleshipService.PlaceShipAsync(new PlaceShipDto
            {
                GameId = vm.GameId,
                PlayerId = userId,
                Size = vm.ShipSize,
                StartRow = vm.StartRow,
                StartColumn = vm.StartColumn,
                Direction = vm.Direction!
            });

            if (!result.IsSuccess)
            {
                TempData["Error"] = result.Message;
                return RedirectToAction(nameof(PlaceShip), new
                {
                    id = vm.GameId,
                    size = vm.ShipSize,
                    row = vm.StartRow,
                    column = vm.StartColumn
                });
            }

            TempData["Success"] = result.Message;

            var details = await _battleshipService.GetGameDetailsAsync(vm.GameId, userId);
            if (details is null)
                return RedirectToAction(nameof(Index));

            return RedirectToGameStage(details);
        }

        public async Task<IActionResult> Waiting(Guid id)
        {
            var userId = GetCurrentUserId();
            var details = await _battleshipService.GetGameDetailsAsync(id, userId);

            if (details is null)
            {
                TempData["Error"] = "No posee permisos para acceder a esta partida.";
                return RedirectToAction(nameof(Index));
            }

            if (!details.IsSettingUp || !details.CurrentUserHasPlacedAllShips)
                return RedirectToGameStage(details);

            var vm = new WaitingOpponentViewModel
            {
                GameId = details.Id,
                OpponentName = GetOpponentName(details, userId),
                OwnBoard = details.OwnBoard.Select(MapBoardCell).ToList()
            };

            return View(vm);
        }

        public async Task<IActionResult> Battle(Guid id)
        {
            var userId = GetCurrentUserId();
            var inactivity = await _battleshipService.CheckInactivityAsync(id);

            if (inactivity.GameFinished)
            {
                TempData["Success"] = inactivity.Message;
                return RedirectToAction(nameof(Result), new { id });
            }

            var details = await _battleshipService.GetGameDetailsAsync(id, userId);
            if (details is null)
            {
                TempData["Error"] = "No posee permisos para acceder a esta partida.";
                return RedirectToAction(nameof(Index));
            }

            if (!details.IsInBattle)
                return RedirectToGameStage(details);

            var isCurrentUserTurn = details.CurrentTurnPlayerId == userId;
            var vm = new BattleViewModel
            {
                GameId = details.Id,
                CurrentUserId = userId,
                CurrentTurnPlayerId = details.CurrentTurnPlayerId,
                OpponentName = GetOpponentName(details, userId),
                IsCurrentUserTurn = isCurrentUserTurn,
                Status = details.Status,
                TurnMessage = isCurrentUserTurn
                    ? "Es tu turno de atacar."
                    : $"Es turno de {GetOpponentName(details, userId)} de atacar.",
                AttackBoard = details.OpponentBoard.Select(MapBoardCell).ToList(),
                SuccessMessage = TempData["Success"] as string,
                ErrorMessage = TempData["Error"] as string
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Attack(AttackCellViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "La celda seleccionada esta fuera del tablero.";
                return RedirectToAction(nameof(Battle), new { id = vm.GameId });
            }

            var userId = GetCurrentUserId();
            var result = await _battleshipService.AttackAsync(new AttackCellDto
            {
                GameId = vm.GameId,
                AttackerId = userId,
                Row = vm.Row,
                Column = vm.Column
            });

            if (result.IsSuccess)
                TempData["Success"] = result.Message;
            else
                TempData["Error"] = result.Message;

            if (result.GameFinished)
                return RedirectToAction(nameof(Result), new { id = vm.GameId });

            return RedirectToAction(nameof(Battle), new { id = vm.GameId });
        }

        public async Task<IActionResult> OwnBoard(Guid id)
        {
            var userId = GetCurrentUserId();
            var details = await _battleshipService.GetGameDetailsAsync(id, userId);

            if (details is null)
            {
                TempData["Error"] = "No posee permisos para acceder a esta partida.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new OwnBoardViewModel
            {
                GameId = details.Id,
                OpponentName = GetOpponentName(details, userId),
                OwnBoard = details.OwnBoard.Select(MapBoardCell).ToList(),
                IsFinishedGame = details.IsFinished
            };

            return View(vm);
        }

        public async Task<IActionResult> Surrender(Guid id)
        {
            var userId = GetCurrentUserId();
            var details = await _battleshipService.GetGameDetailsAsync(id, userId);

            if (details is null || details.IsFinished)
            {
                TempData["Error"] = "La partida seleccionada ya no se encuentra disponible.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new SurrenderViewModel
            {
                GameId = details.Id,
                OpponentName = GetOpponentName(details, userId)
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Surrender")]
        public async Task<IActionResult> SurrenderConfirmed(Guid id)
        {
            var userId = GetCurrentUserId();
            var result = await _battleshipService.SurrenderAsync(id, userId);

            if (!result.IsSuccess)
            {
                TempData["Error"] = result.Message;
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Result(Guid id, bool opponentBoard = false, bool ownPlacementBoard = false)
        {
            var userId = GetCurrentUserId();
            var details = await _battleshipService.GetGameDetailsAsync(id, userId);

            if (details is null || !details.IsFinished)
            {
                TempData["Error"] = "No posee permisos para visualizar el resultado de esta partida.";
                return RedirectToAction(nameof(Index));
            }

            var board = ResolveResultBoard(details, opponentBoard, ownPlacementBoard);
            var mappedBoard = board.Select(c =>
            {
                var cellVm = MapBoardCell(c);
                if (opponentBoard && !ownPlacementBoard)
                {
                    cellVm.HasShip = false;
                }
                return cellVm;
            }).ToList();

            var vm = new GameResultViewModel
            {
                GameId = details.Id,
                FriendName = GetOpponentName(details, userId),
                Result = details.WinnerId == userId ? "Ganada" : "Perdida",
                WinnerName = details.WinnerId == userId ? "Yo" : GetOpponentName(details, userId),
                CreatedAt = details.CreatedAt,
                FinishedAt = details.FinishedAt,
                DurationHours = CalculateDurationHours(details.CreatedAt, details.FinishedAt ?? DateTime.UtcNow),
                ShowingOpponentAttackBoard = opponentBoard,
                BoardTitle = GetResultBoardTitle(opponentBoard, ownPlacementBoard),
                Board = mappedBoard
            };

            return View(vm);
        }


        #region  Helpers
        private async Task RefreshInBattleGamesAsync(string userId)
        {
            var activeGames = await _battleshipService.GetActiveGamesAsync(userId);
            foreach (var game in activeGames.Where(g => g.IsInBattle))
            {
                await _battleshipService.CheckInactivityAsync(game.Id);
            }
        }

        private async Task<CreateGameViewModel> BuildCreateGameViewModelAsync(string userId, string? search)
        {
            var activeGames = await _battleshipService.GetActiveGamesAsync(userId);
            var activeOpponentIds = activeGames
                .Select(g => g.CreatorId == userId ? g.OpponentId : g.CreatorId)
                .ToHashSet();

            var friends = await _friendshipService.GetActiveFriendsAsync(userId, search);
            var availableFriends = friends
                .Where(f => !activeOpponentIds.Contains(f.FriendId))
                .Select(f => new AvailableBattleshipFriendViewModel
                {
                    Id = f.FriendId,
                    FullName = f.FriendName,
                    UserName = f.FriendUserName,
                    ProfilePhoto = f.FriendPhoto,
                    MutualFriendsCount = f.MutualFriendsCount
                })
                .ToList();

            return new CreateGameViewModel
            {
                SearchUserName = search,
                AvailableFriends = availableFriends
            };
        }

        private IActionResult RedirectToGameStage(GameDetailsDto details)
        {
            if (details.IsSettingUp)
            {
                return details.CurrentUserHasPlacedAllShips
                    ? RedirectToAction(nameof(Waiting), new { id = details.Id })
                    : RedirectToAction(nameof(SelectShip), new { id = details.Id });
            }

            if (details.IsInBattle)
                return RedirectToAction(nameof(Battle), new { id = details.Id });

            return RedirectToAction(nameof(Result), new { id = details.Id });
        }

        private static ActiveGameViewModel MapActiveGame(GameSummaryDto game, string userId)
        {
            return new ActiveGameViewModel
            {
                Id = game.Id,
                FriendName = GetOpponentName(game, userId),
                CreatedAt = game.CreatedAt,
                DurationHours = CalculateDurationHours(game.CreatedAt, DateTime.UtcNow),
                Status = game.Status
            };
        }

        private static FinishedGameViewModel MapFinishedGame(GameSummaryDto game, string userId)
        {
            var finishedAt = game.FinishedAt ?? DateTime.UtcNow;

            return new FinishedGameViewModel
            {
                Id = game.Id,
                FriendName = GetOpponentName(game, userId),
                CreatedAt = game.CreatedAt,
                FinishedAt = game.FinishedAt,
                DurationHours = CalculateDurationHours(game.CreatedAt, finishedAt),
                Result = game.WinnerId == userId ? "Ganada" : "Perdida",
                WinnerName = game.WinnerId == userId ? "Yo" : GetOpponentName(game, userId)
            };
        }

        private PlaceShipViewModel BuildPlaceShipViewModel(GameDetailsDto details, string userId, int size, int row, int column)
        {
            return new PlaceShipViewModel
            {
                GameId = details.Id,
                ShipSize = size,
                StartRow = row,
                StartColumn = column,
                OpponentName = GetOpponentName(details, userId),
                Directions = BuildDirectionOptions(),
                OwnBoard = details.OwnBoard.Select(MapBoardCell).ToList()
            };
        }

        private static ShipOptionViewModel MapPendingShip(PendingShipDto pendingShip)
        {
            return new ShipOptionViewModel
            {
                Size = pendingShip.Size,
                RemainingCount = pendingShip.RemainingCount,
                Label = pendingShip.RemainingCount == 1
                    ? $"Barco de {pendingShip.Size} posiciones"
                    : $"Barcos de {pendingShip.Size} posiciones"
            };
        }

        private static bool HasPendingShip(IEnumerable<PendingShipDto> pendingShips, int size)
        {
            return pendingShips.Any(ship => ship.Size == size && ship.RemainingCount > 0);
        }

        private static List<DirectionOptionViewModel> BuildDirectionOptions()
        {
            return new List<DirectionOptionViewModel>
            {
                
                new() { Value = "Up", Text = "Hacia arriba" },
                new() { Value = "Down", Text = "Hacia abajo" },
                new() { Value = "Right", Text = "Hacia la derecha" },
                new() { Value = "Left", Text = "Hacia la izquierda" }
            };
        }

        private static IReadOnlyList<BoardCellDto> ResolveResultBoard(GameDetailsDto details, bool opponentBoard, bool ownPlacementBoard)
        {
            if (ownPlacementBoard)
                return details.OwnBoard;

            return opponentBoard ? details.OwnBoard : details.OpponentBoard;
        }

        private static string GetResultBoardTitle(bool opponentBoard, bool ownPlacementBoard)
        {
            if (ownPlacementBoard)
                return "Mi tablero de posicionamiento";

            return opponentBoard ? "Tablero de ataque del oponente" : "Mi tablero de ataque";
        }

        private static BoardCellViewModel MapBoardCell(BoardCellDto cell)
        {
            return new BoardCellViewModel
            {
                Row = cell.Row,
                Column = cell.Column,
                HasShip = cell.HasShip,
                IsHit = cell.IsHit,
                WasAttacked = cell.WasAttacked,
                AttackResult = cell.AttackResult
            };
        }

        private static string GetOpponentName(GameSummaryDto game, string userId)
        {
            return game.CreatorId == userId ? game.OpponentName : game.CreatorName;
        }

        private static string GetOpponentName(GameDetailsDto game, string userId)
        {
            return game.CreatorId == userId ? game.OpponentName : game.CreatorName;
        }

        private static double CalculateDurationHours(DateTime start, DateTime end)
        {
            return Math.Max(0, (end - start).TotalHours);
        }
    }
    #endregion
}
