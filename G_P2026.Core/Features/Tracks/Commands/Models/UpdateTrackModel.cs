using G_P2026.Core.Bases;
using G_P2026.Data.DTOs.Tracks;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace G_P2026.Core.Features.Tracks.Commands.Models
{
    public class UpdateTrackModel : IRequest<Response<TrackDto>>
    {
        public int TrackId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Type { get; set; }
        public string? IconUrl { get; set; }
        public IFormFile? IconImage { get; set; }
        public List<string>? KeyTechnologies { get; set; }
        public List<string>? LearningPath { get; set; }
        public bool? IsActive { get; set; }
    }
}
