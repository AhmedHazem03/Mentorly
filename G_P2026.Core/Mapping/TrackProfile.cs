using AutoMapper;
using G_P2026.Core.Features.Tracks.Commands.Models;
using G_P2026.Data.DTOs.Tracks;

namespace G_P2026.Core.Mapping
{
    public class TrackProfile : Profile
    {
        public TrackProfile()
        {
            // IconImage (IFormFile) is uploaded in the handler before mapping; IconUrl is set after upload.
            // AutoMapper ignores source members with no matching destination.
            CreateMap<CreateTrackModel, CreateTrackDto>()
                .ForMember(dest => dest.IconUrl, opt => opt.MapFrom(src => src.IconUrl));

            CreateMap<UpdateTrackModel, UpdateTrackDto>()
                .ForMember(dest => dest.IconUrl, opt => opt.MapFrom(src => src.IconUrl));
        }
    }
}
