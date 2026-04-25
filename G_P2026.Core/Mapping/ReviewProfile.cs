using AutoMapper;
using G_P2026.Core.Features.Reviews.Commands.Models;
using G_P2026.Data.DTOs.Reviews;

namespace G_P2026.Core.Mapping
{
    public class ReviewProfile : Profile
    {
        public ReviewProfile()
        {
            CreateMap<CreateReviewModel, CreateReviewDto>();
            CreateMap<UpdateReviewModel, UpdateReviewDto>();
        }
    }
}
