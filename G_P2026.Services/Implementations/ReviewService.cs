using G_P2026.Data.DTOs.Reviews;
using G_P2026.Data.Entities;
using G_P2026.Infastructure.Context;
using G_P2026.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace G_P2026.Services.Implementations
{
    public class ReviewService : IReviewService
    {
        private readonly APP_Identity _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReviewService(APP_Identity db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // ── Reads ──────────────────────────────────────────────────────────

        public async Task<List<ReviewSummaryDto>> GetMentorReviewsAsync(
            string mentorId, int pageNumber = 1, int pageSize = 10)
        {
            return await _db.Reviews
                .AsNoTracking()
                .Where(r => r.MentorId == mentorId)
                .OrderByDescending(r => r.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new ReviewSummaryDto
                {
                    ReviewId                = r.ReviewId,
                    StudentName             = r.IsAnonymous
                                                ? "Anonymous"
                                                : _db.Users.Where(u => u.Id == r.StudentId).Select(u => u.UserName).FirstOrDefault() ?? string.Empty,
                    StudentProfileImageUrl  = r.IsAnonymous
                                                ? null
                                                : _db.Users.Where(u => u.Id == r.StudentId).Select(u => u.ProfileImageUrl).FirstOrDefault(),
                    MentorName              = _db.Users.Where(u => u.Id == r.MentorId).Select(u => u.UserName).FirstOrDefault() ?? string.Empty,
                    SessionId               = r.SessionId,
                    Rating                  = r.Rating,
                    Comment                 = r.Comment,
                    IsAnonymous             = r.IsAnonymous,
                    CreatedAt               = r.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<MentorRatingStatsDto?> GetMentorRatingStatsAsync(string mentorId)
        {
            var mentor = await _userManager.FindByIdAsync(mentorId);
            if (mentor == null || !await _userManager.IsInRoleAsync(mentor, "Mentor"))
                return null;

            var stats = await _db.Reviews
                .Where(r => r.MentorId == mentorId)
                .GroupBy(r => r.MentorId)
                .Select(g => new MentorRatingStatsDto
                {
                    MentorId      = mentorId,
                    MentorName    = mentor.UserName ?? string.Empty,
                    AverageRating = g.Average(r => (double)r.Rating),
                    TotalReviews  = g.Count(),
                    FiveStars     = g.Count(r => r.Rating == 5),
                    FourStars     = g.Count(r => r.Rating == 4),
                    ThreeStars    = g.Count(r => r.Rating == 3),
                    TwoStars      = g.Count(r => r.Rating == 2),
                    OneStar       = g.Count(r => r.Rating == 1)
                })
                .FirstOrDefaultAsync();

            // If mentor exists but has no reviews → return zero stats
            if (stats == null)
            {
                return new MentorRatingStatsDto
                {
                    MentorId      = mentorId,
                    MentorName    = mentor.UserName ?? string.Empty,
                    AverageRating = 0,
                    TotalReviews  = 0,
                    FiveStars     = 0,
                    FourStars     = 0,
                    ThreeStars    = 0,
                    TwoStars      = 0,
                    OneStar       = 0
                };
            }

            return stats;
        }

        public async Task<ReviewDto?> GetReviewByIdAsync(int reviewId, string userId)
        {
            var review = await _db.Reviews
                .AsNoTracking()
                .Where(r => r.ReviewId == reviewId)
                .Select(r => new ReviewDto
                {
                    ReviewId               = r.ReviewId,
                    StudentId              = r.StudentId,
                    StudentName            = (r.IsAnonymous && r.StudentId != userId)
                                               ? "Anonymous"
                                               : _db.Users.Where(u => u.Id == r.StudentId).Select(u => u.UserName).FirstOrDefault() ?? string.Empty,
                    StudentProfileImageUrl = (r.IsAnonymous && r.StudentId != userId)
                                               ? null
                                               : _db.Users.Where(u => u.Id == r.StudentId).Select(u => u.ProfileImageUrl).FirstOrDefault(),
                    MentorId               = r.MentorId,
                    MentorName             = _db.Users.Where(u => u.Id == r.MentorId).Select(u => u.UserName).FirstOrDefault() ?? string.Empty,
                    SessionId              = r.SessionId,
                    Rating                 = r.Rating,
                    Comment                = r.Comment,
                    IsAnonymous            = r.IsAnonymous,
                    CreatedAt              = r.CreatedAt
                })
                .FirstOrDefaultAsync();

            return review;
        }

        public async Task<List<ReviewSummaryDto>> GetMyReviewsAsync(
            string studentId, int pageNumber = 1, int pageSize = 10)
        {
            return await _db.Reviews
                .AsNoTracking()
                .Where(r => r.StudentId == studentId)
                .OrderByDescending(r => r.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new ReviewSummaryDto
                {
                    ReviewId               = r.ReviewId,
                    StudentName            = _db.Users.Where(u => u.Id == r.StudentId).Select(u => u.UserName).FirstOrDefault() ?? string.Empty,
                    StudentProfileImageUrl = _db.Users.Where(u => u.Id == r.StudentId).Select(u => u.ProfileImageUrl).FirstOrDefault(),
                    MentorName             = _db.Users.Where(u => u.Id == r.MentorId).Select(u => u.UserName).FirstOrDefault() ?? string.Empty,
                    SessionId              = r.SessionId,
                    Rating                 = r.Rating,
                    Comment                = r.Comment,
                    IsAnonymous            = r.IsAnonymous,
                    CreatedAt              = r.CreatedAt
                })
                .ToListAsync();
        }

        // ── Writes ─────────────────────────────────────────────────────────

        public async Task<ReviewDto> CreateReviewAsync(CreateReviewDto dto, string studentId)
        {
            // 1. Validate mentor exists and is in "Mentor" role
            var mentor = await _userManager.FindByIdAsync(dto.MentorId);
            if (mentor == null)
                throw new InvalidOperationException("المرشد غير موجود.");
            if (!await _userManager.IsInRoleAsync(mentor, "Mentor"))
                throw new InvalidOperationException("المستخدم المحدد ليس مرشداً.");

            // 2. Duplicate check — one review per (Student + Mentor)
            var alreadyReviewed = await _db.Reviews.AnyAsync(r =>
                r.StudentId == studentId && r.MentorId == dto.MentorId);
            if (alreadyReviewed)
                throw new InvalidOperationException("لقد قمت بتقييم هذا المرشد مسبقاً.");

            // 3. Rating range validation (defense-in-depth)
            if (dto.Rating < 1 || dto.Rating > 5)
                throw new InvalidOperationException("يجب أن يكون التقييم بين 1 و 5.");

            // 4. Create entity — SessionId stored as-is (no validation per plan)
            var review = new Review
            {
                StudentId   = studentId,
                MentorId    = dto.MentorId,
                SessionId   = dto.SessionId,
                Rating      = dto.Rating,
                Comment     = dto.Comment,
                IsAnonymous = dto.IsAnonymous,
                CreatedAt   = DateTime.UtcNow
            };

            _db.Reviews.Add(review);
            await _db.SaveChangesAsync();

            var student = await _userManager.FindByIdAsync(studentId);

            return new ReviewDto
            {
                ReviewId    = review.ReviewId,
                StudentId   = review.StudentId,
                StudentName = student?.UserName ?? string.Empty,
                MentorId    = review.MentorId,
                MentorName  = mentor.UserName ?? string.Empty,
                SessionId   = review.SessionId,
                Rating      = review.Rating,
                Comment     = review.Comment,
                IsAnonymous = review.IsAnonymous,
                CreatedAt   = review.CreatedAt
            };
        }

        public async Task<ReviewDto?> UpdateReviewAsync(UpdateReviewDto dto, string studentId)
        {
            var review = await _db.Reviews
                .FirstOrDefaultAsync(r => r.ReviewId == dto.ReviewId && r.StudentId == studentId);

            if (review == null) return null;

            if (dto.Rating.HasValue)      review.Rating      = dto.Rating.Value;
            if (dto.Comment != null)      review.Comment     = dto.Comment;
            if (dto.IsAnonymous.HasValue) review.IsAnonymous = dto.IsAnonymous.Value;

            await _db.SaveChangesAsync();

            // Second query to get joined data (same pattern as UpdateSessionAsync)
            return await _db.Reviews
                .AsNoTracking()
                .Where(r => r.ReviewId == review.ReviewId)
                .Select(r => new ReviewDto
                {
                    ReviewId    = r.ReviewId,
                    StudentId   = r.StudentId,
                    StudentName = _db.Users.Where(u => u.Id == r.StudentId).Select(u => u.UserName).FirstOrDefault() ?? string.Empty,
                    MentorId    = r.MentorId,
                    MentorName  = _db.Users.Where(u => u.Id == r.MentorId).Select(u => u.UserName).FirstOrDefault() ?? string.Empty,
                    SessionId   = r.SessionId,
                    Rating      = r.Rating,
                    Comment     = r.Comment,
                    IsAnonymous = r.IsAnonymous,
                    CreatedAt   = r.CreatedAt
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> DeleteReviewAsync(int reviewId, string studentId)
        {
            var rows = await _db.Reviews
                .Where(r => r.ReviewId == reviewId && r.StudentId == studentId)
                .ExecuteDeleteAsync();
            return rows > 0;
        }
    }
}
