using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Dtos;
using Movie.Core.Exceptions;
using Movie.Core.Models;
using Movie.Core.Paging;
using Movie.Service.Contracts;

namespace Movie.Services
{
	internal class ReviewService(IUnitOfWork unitOfWork) : IReviewService
	{
		private const int MaxReviews = 10;
		private const int MaxReviewsOldMovie = 5;
		private const int OldMovieAgeInYears = 20;

		public async Task<ReviewDto> CreateReviewForMovieAsync(int movieId, ReviewCreateDto reviewCreateDto)
		{
			var movie = await unitOfWork.Movies.GetAsync(movieId);

			if (movie == null)
			{
				throw new NotFoundException($"No movie was found with id {movieId}");
			}

			var reviewCount = await unitOfWork.Reviews.CountByMovieAsync(movieId);

			var isOldMovie = DateTime.Now.Year - movie.Year > OldMovieAgeInYears;
			var maxReviews = isOldMovie ? MaxReviewsOldMovie : MaxReviews;

			if (reviewCount >= maxReviews)
			{
				throw new BadRequestException(
					$"The movie '{movie.Title}' already has {reviewCount} reviews. The maximum is {maxReviews}.");
			}

			var entity = new Review
			{
				ReviewerName = reviewCreateDto.ReviewerName,
				Comment = reviewCreateDto.Comment,
				Rating = reviewCreateDto.Rating,
				MovieId = movieId
			};

			unitOfWork.Reviews.Add(entity);
			await unitOfWork.CompleteAsync();

			var reviewDto = new ReviewDto
			{
				Id = entity.Id,
				ReviewerName = entity.ReviewerName,
				Comment = entity.Comment,
				Rating = entity.Rating,
			};

			return reviewDto;
		}

		public async Task DeleteReviewAsync(int id)
		{
			var review = await unitOfWork.Reviews.GetAsync(id);

			if (review == null)
			{
				throw new NotFoundException($"Review with id {id} was not found");
			}

			unitOfWork.Reviews.Remove(review);
			await unitOfWork.CompleteAsync();
		}

		public async Task<ReviewDto> GetReviewByIdAsync(int id)
		{
			var entity = await unitOfWork.Reviews.GetAsync(id);

			if (entity == null)
			{
				throw new NotFoundException($"Review with id {id} was not found");
			}

			var reviewDto = new ReviewDto
			{
				Id = entity.Id,
				ReviewerName = entity.ReviewerName,
				Comment = entity.Comment,
				Rating = entity.Rating,
			};

			return reviewDto;
		}

		public async Task<PagedResult<ReviewDto>> GetReviewsAsync(PagingParameters paging)
		{
			var reviews = await unitOfWork.Reviews.GetAllAsync(paging);

			var reviewDtos = reviews.Data
				.Select(r => new ReviewDto
				{
					Id = r.Id,
					ReviewerName = r.ReviewerName,
					Comment = r.Comment,
					Rating = r.Rating,
				})
				.ToList();

			return new PagedResult<ReviewDto>
			{
				Data = reviewDtos,
				Meta = reviews.Meta
			};
		}

		public async Task<PagedResult<ReviewDto>> GetReviewsForMovieAsync(int movieId, PagingParameters paging)
		{
			var movieExists = await unitOfWork.Movies.AnyAsync(movieId);

			if (!movieExists)
			{
				throw new NotFoundException($"No movie was found with id {movieId}");
			}

			var reviews = await unitOfWork.Reviews.ByMovieAsync(movieId, paging);

			var reviewDtos = reviews.Data
				.Select(r => new ReviewDto
				{
					Id = r.Id,
					ReviewerName = r.ReviewerName,
					Comment = r.Comment,
					Rating = r.Rating
				})
				.ToList();

			return new PagedResult<ReviewDto>
			{
				Data = reviewDtos,
				Meta = reviews.Meta
			};
		}

		public async Task UpdateReviewAsync(int id, ReviewUpdateDto reviewUpdateDto)
		{
			var entity = await unitOfWork.Reviews.GetAsync(id);

			if (entity == null)
			{
				throw new NotFoundException($"Review with id {id} was not found");
			}

			entity.ReviewerName = reviewUpdateDto.ReviewerName;
			entity.Comment = reviewUpdateDto.Comment;
			entity.Rating = reviewUpdateDto.Rating;
			
			await unitOfWork.CompleteAsync();
		}
	}
}
