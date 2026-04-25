using AutoMapper;
using G_P2026.Core.Bases;
using G_P2026.Core.Features.Reviews.Commands.Models;
using G_P2026.Data.DTOs.Reviews;
using G_P2026.Services.Interfaces;
using MediatR;

namespace G_P2026.Core.Features.Reviews.Commands.Handlers
{
    public class ReviewCommandHandler : ResponseHandler,
        IRequestHandler<CreateReviewModel, Response<ReviewDto>>,
        IRequestHandler<UpdateReviewModel, Response<ReviewDto>>,
        IRequestHandler<DeleteReviewModel, Response<bool>>
    {
        private readonly IReviewService _reviewService;
        private readonly INotificationService _notificationService;
        private readonly IMapper _mapper;

        public ReviewCommandHandler(
            IReviewService reviewService,
            INotificationService notificationService,
            IMapper mapper)
        {
            _reviewService = reviewService;
            _notificationService = notificationService;
            _mapper = mapper;
        }

        public async Task<Response<ReviewDto>> Handle(CreateReviewModel request, CancellationToken cancellationToken)
        {
            try
            {
                var dto = _mapper.Map<CreateReviewDto>(request);
                var result = await _reviewService.CreateReviewAsync(dto, request.StudentId);

                // Notify mentor about the new review
                await _notificationService.CreateNotificationAsync(
                    userId: result.MentorId,
                    title: "New Review",
                    body: $"You have a new review from {result.StudentName}",
                    type: "NewReview",
                    referenceId: result.ReviewId);

                return Created(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest<ReviewDto>(ex.Message);
            }
        }

        public async Task<Response<ReviewDto>> Handle(UpdateReviewModel request, CancellationToken cancellationToken)
        {
            var dto = _mapper.Map<UpdateReviewDto>(request);
            var result = await _reviewService.UpdateReviewAsync(dto, request.StudentId);
            if (result == null)
                return NotFound<ReviewDto>("التقييم غير موجود أو لا يخصك.");
            return Success(result);
        }

        public async Task<Response<bool>> Handle(DeleteReviewModel request, CancellationToken cancellationToken)
        {
            var deleted = await _reviewService.DeleteReviewAsync(request.ReviewId, request.StudentId);
            if (!deleted)
                return NotFound<bool>("التقييم غير موجود أو لا يخصك.");
            return Deleted<bool>("تم حذف التقييم بنجاح.");
        }
    }
}
