using AutoMapper;
using G_P2026.Core.Features.Sessions.Commands.Models;
using G_P2026.Data.DTOs.Sessions;

namespace G_P2026.Core.Mapping
{
    public class SessionProfile : Profile
    {
        public SessionProfile()
        {
            CreateMap<CreateSessionModel, CreateSessionDto>();
            CreateMap<UpdateSessionModel, UpdateSessionDto>();
        }
    }
}
