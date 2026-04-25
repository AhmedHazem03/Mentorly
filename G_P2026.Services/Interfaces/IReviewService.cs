using G_P2026.Data.DTOs.Reviews;

namespace G_P2026.Services.Interfaces
{
    public interface IReviewService
    {
        // ── Reads ──
        Task<List<ReviewSummaryDto>> GetMentorReviewsAsync(string mentorId, int pageNumber = 1, int pageSize = 10);
        Task<MentorRatingStatsDto?> GetMentorRatingStatsAsync(string mentorId);
        Task<ReviewDto?> GetReviewByIdAsync(int reviewId, string userId);
        Task<List<ReviewSummaryDto>> GetMyReviewsAsync(string studentId, int pageNumber = 1, int pageSize = 10);

        // ── Writes ──
        Task<ReviewDto> CreateReviewAsync(CreateReviewDto dto, string studentId);
        Task<ReviewDto?> UpdateReviewAsync(UpdateReviewDto dto, string studentId);
        Task<bool> DeleteReviewAsync(int reviewId, string studentId);
    }
}
