using AutoMapper;
using LinkUpPro.Application.DTOs.Battleship;
using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Enums;

namespace LinkUpPro.Application.Mappings
{
    public class BattleshipProfile : Profile
    {
        public BattleshipProfile()
        {
            // Mapeo para el listado e historial rápido de partidas
            CreateMap<Game, GameSummaryDto>()
                .ForMember(dest => dest.CreatorName, opt => opt.MapFrom(src =>
                    src.Creator != null ? $"{src.Creator.Name} {src.Creator.LastName}" : string.Empty))
                .ForMember(dest => dest.OpponentName, opt => opt.MapFrom(src =>
                    src.Opponent != null ? $"{src.Opponent.Name} {src.Opponent.LastName}" : string.Empty))
                .ForMember(dest => dest.WinnerName, opt => opt.MapFrom(src =>
                    src.Winner != null ? $"{src.Winner.Name} {src.Winner.LastName}" : string.Empty))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.IsInBattle, opt => opt.MapFrom(src => src.Status == GameStatus.InBattle));

            // Mapeo detallado de la partida
            CreateMap<Game, GameDetailsDto>()
                .ForMember(dest => dest.CreatorName, opt => opt.MapFrom(src =>
                    src.Creator != null ? $"{src.Creator.Name} {src.Creator.LastName}" : string.Empty))
                .ForMember(dest => dest.OpponentName, opt => opt.MapFrom(src =>
                    src.Opponent != null ? $"{src.Opponent.Name} {src.Opponent.LastName}" : string.Empty))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.OwnBoard, opt => opt.Ignore())       // Se calculará a mano en el servicio según el usuario
                .ForMember(dest => dest.OpponentBoard, opt => opt.Ignore()); // Se calculará a mano en el servicio según el usuario
        }
    }
}
