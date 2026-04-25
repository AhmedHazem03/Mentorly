using G_P2026.Core.Bases;
using G_P2026.Core.Features.Reviews.Queries.Models;
using G_P2026.Data.DTOs.Reviews;
using G_P2026.Services.Interfaces;
using MediatR;

namespace G_P2026.Core.Features.Reviews.Queries.Handlers
{
    public class ReviewQueryHandler : ResponseHandler,
        IRequestHandler<GetMentorReviewsModel, Response<List<ReviewSummaryDto>>>,
        IRequestHandler<GetMentorRatingStatsModel, Response<MentorRatingStatsDto>>,
        IRequestHandler<GetReviewByIdModel, Response<ReviewDto>>,
        IRequestHandler<GetMyReviewsModel, Response<List<ReviewSummaryDto>>>
    {
        private readonly IReviewService _reviewService;

        public ReviewQueryHandler(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public async Task<Response<List<ReviewSummaryDto>>> Handle(GetMentorReviewsModel request, CancellationToken cancellationToken)
        {
            var reviews = await _reviewService.GetMentorReviewsAsync(
                request.MentorId, request.PageNumber, request.PageSize);

            if (reviews == null || !reviews.Any())
                return NotFound<List<ReviewSummaryDto>>("لم يتم العثور على تقييمات لهذا المرشد.");

            return Success(reviews);
        }

        public async Task<Response<MentorRatingStatsDto>> Handle(GetMentorRatingStatsModel request, CancellationToken cancellationToken)
        {
            var stats = await _reviewService.GetMentorRatingStatsAsync(request.MentorId);
            if (stats == null)
                return NotFound<MentorRatingStatsDto>("المرشد غير موجود.");
            return Success(stats);
        }

        public async Task<Response<ReviewDto>> Handle(GetReviewByIdModel request, CancellationToken cancellationToken)
        {
            var review = await _reviewService.GetReviewByIdAsync(request.ReviewId, request.UserId);
            if (review == null)
                return NotFound<ReviewDto>("التقييم غير موجود.");
            return Success(review);
        }

        public async Task<Response<List<ReviewSummaryDto>>> Handle(GetMyReviewsModel request, CancellationToken cancellationToken)
        {
            var reviews = await _reviewService.GetMyReviewsAsync(
                request.StudentId, request.PageNumber, request.PageSize);

            if (reviews == null || !reviews.Any())
                return NotFound<List<ReviewSummaryDto>>("لم يتم العثور على تقييمات.");

            return Success(reviews);
        }
    }
}
