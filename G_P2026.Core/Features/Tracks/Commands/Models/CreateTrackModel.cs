using G_P2026.Core.Bases;
using G_P2026.Data.DTOs.Tracks;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace G_P2026.Core.Features.Tracks.Commands.Models
{
    public class CreateTrackModel : IRequest<Response<TrackDto>>
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string Type { get; set; } = null!;
        public string? IconUrl { get; set; }
        public IFormFile? IconImage { get; set; }
        public List<string>? KeyTechnologies { get; set; }
        public List<string>? LearningPath { get; set; }
    }
}
