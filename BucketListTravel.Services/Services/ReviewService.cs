using BucketListTravel.Data.Models;
using BucketListTravel.Repository.Contracts;
using BucketListTravel.Services.DTOs;
using BucketListTravel.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using static BucketListTravel.Common.EntityValidation;

namespace BucketListTravel.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IDestinationRepository _destinationRepository;

        public ReviewService(
            IReviewRepository reviewRepository,
            IDestinationRepository destinationRepository)
        {
            _reviewRepository = reviewRepository;
            _destinationRepository = destinationRepository;
        }

        public async Task<string?> GetDestinationNameForCreateAsync(int destinationId, string userId)
        {
            if (destinationId <= 0 || string.IsNullOrWhiteSpace(userId))
            {
                return null;
            }

            bool alreadyReviewed = await _reviewRepository
                .AllAsNoTracking()
                .AnyAsync(r => r.DestinationId == destinationId && r.AuthorId == userId);

            if (alreadyReviewed)
            {
                return null;
            }

            return await _destinationRepository
                .AllAsNoTracking()
                .Where(d => d.Id == destinationId)
                .Select(d => d.Name)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> HasUserReviewedAsync(int destinationId, string userId)
        {
            if (destinationId <= 0 || string.IsNullOrWhiteSpace(userId))
            {
                return false;
            }

            return await _reviewRepository
                .AllAsNoTracking()
                .AnyAsync(r => r.DestinationId == destinationId && r.AuthorId == userId);
        }

        public async Task<bool> CreateAsync(CreateReviewDto dto, string userId)
        {
            if (dto == null || dto.DestinationId <= 0 || string.IsNullOrWhiteSpace(userId))
            {
                return false;
            }

            if (!IsValidReviewInput(dto.Rating, dto.Comment))
            {
                return false;
            }

            bool destinationExists = await _destinationRepository
                .AllAsNoTracking()
                .AnyAsync(d => d.Id == dto.DestinationId);

            if (!destinationExists)
            {
                return false;
            }

            bool alreadyReviewed = await _reviewRepository
                .AllAsNoTracking()
                .AnyAsync(r => r.DestinationId == dto.DestinationId && r.AuthorId == userId);

            if (alreadyReviewed)
            {
                return false;
            }

            var review = new Review
            {
                DestinationId = dto.DestinationId,
                AuthorId = userId,
                Rating = dto.Rating,
                Comment = dto.Comment.Trim(),
                CreatedOn = DateTime.UtcNow
            };

            await _reviewRepository.AddAsync(review);

            try
            {
                await _reviewRepository.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return false;
            }

            return true;
        }

        public async Task<ReviewForEditDto?> GetForEditAsync(int id, string userId)
        {
            if (id <= 0 || string.IsNullOrWhiteSpace(userId))
            {
                return null;
            }

            return await _reviewRepository
                .AllAsNoTracking()
                .Where(r => r.Id == id && r.AuthorId == userId)
                .Select(r => new ReviewForEditDto
                {
                    Id = r.Id,
                    DestinationId = r.DestinationId,
                    DestinationName = r.Destination.Name,
                    Rating = r.Rating,
                    Comment = r.Comment
                })
                .FirstOrDefaultAsync();
        }

        public async Task<int?> UpdateAsync(UpdateReviewDto dto, string userId)
        {
            if (dto == null || dto.Id <= 0 || string.IsNullOrWhiteSpace(userId))
            {
                return null;
            }

            if (!IsValidReviewInput(dto.Rating, dto.Comment))
            {
                return null;
            }

            Review? review = await _reviewRepository
                .All()
                .FirstOrDefaultAsync(r => r.Id == dto.Id && r.AuthorId == userId);

            if (review == null)
            {
                return null;
            }

            review.Rating = dto.Rating;
            review.Comment = dto.Comment.Trim();

            await _reviewRepository.SaveChangesAsync();

            return review.DestinationId;
        }

        public async Task<int?> DeleteAsync(int id, string userId, bool isAdmin = false)
        {
            if (id <= 0 || string.IsNullOrWhiteSpace(userId))
            {
                return null;
            }

            Review? review = await _reviewRepository
                .All()
                .FirstOrDefaultAsync(r => r.Id == id && (isAdmin || r.AuthorId == userId));

            if (review == null)
            {
                return null;
            }

            int destinationId = review.DestinationId;

            _reviewRepository.Remove(review);
            await _reviewRepository.SaveChangesAsync();

            return destinationId;
        }

        private static bool IsValidReviewInput(int rating, string? comment)
        {
            if (rating < ReviewRatingMinValue || rating > ReviewRatingMaxValue)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(comment))
            {
                return false;
            }

            int trimmedLength = comment.Trim().Length;
            return trimmedLength >= ReviewCommentMinLength && trimmedLength <= ReviewCommentMaxLength;
        }
    }
}
