using Moq;
using Movie.Core.DomainContracts;
using Movie.Core.Dtos;
using Movie.Core.Exceptions;
using Movie.Core.Models;

namespace Movie.Services.Tests
{
	public class MovieServiceTests
	{
		[Fact]
		public async Task CreateMovieAsync_TitleAlreadyExists_ThrowsConflictException()
		{
			// Arrange
			var genres = new Mock<IGenreRepository>();
			var movies = new Mock<IMovieRepository>();
			var unitOfWork = new Mock<IUnitOfWork>();

			unitOfWork.Setup(u => u.Genres).Returns(genres.Object);
			unitOfWork.Setup(u => u.Movies).Returns(movies.Object);

			genres.Setup(g => g.AnyAsync(1)).ReturnsAsync(true);
			movies.Setup(m => m.TitleExistsAsync("The Matrix", It.IsAny<int?>())).ReturnsAsync(true);

			var service = new MovieService(unitOfWork.Object);
			var dto = new MovieCreateDto { Title = "The Matrix", Year = 1999, GenreId = 1, Duration = 136 };

			// Act + Assert
			await Assert.ThrowsAsync<ConflictException>(() => service.CreateMovieAsync(dto));

			// Nothing should be saved
			unitOfWork.Verify(u => u.CompleteAsync(), Times.Never);
		}

		[Fact]
		public async Task CreateMovieAsync_ValidMovie_SavesAndReturnsDto()
		{
			// Arrange
			var genres = new Mock<IGenreRepository>();
			var movies = new Mock<IMovieRepository>();
			var unitOfWork = new Mock<IUnitOfWork>();

			unitOfWork.Setup(u => u.Genres).Returns(genres.Object);
			unitOfWork.Setup(u => u.Movies).Returns(movies.Object);

			genres.Setup(g => g.AnyAsync(1)).ReturnsAsync(true);
			movies.Setup(m => m.TitleExistsAsync("The Matrix", It.IsAny<int?>())).ReturnsAsync(false);

			// The service fetches the movie again after saving, so needs to return something
			movies.Setup(m => m.GetAsync(It.IsAny<int>(), It.IsAny<bool>()))
				.ReturnsAsync(new VideoMovie
				{
					Id = 1,
					Title = "The Matrix",
					Year = 1999,
					Duration = 136,
					Genre = new Genre { Id = 1, Name = "Sci-Fi" }
				});

			var service = new MovieService(unitOfWork.Object);
			var dto = new MovieCreateDto { Title = "The Matrix", Year = 1999, GenreId = 1, Duration = 136 };

			// Act
			var result = await service.CreateMovieAsync(dto);

			// Assert
			Assert.Equal("The Matrix", result.Title);
			Assert.Equal("Sci-Fi", result.Genre);
			movies.Verify(m => m.Add(It.IsAny<VideoMovie>()), Times.Once);
			unitOfWork.Verify(u => u.CompleteAsync(), Times.Once);
		}

		[Fact]
		public async Task CreateMovieAsync_GenreDoesNotExist_ThrowsBadRequestException()
		{
			// Arrange
			var genres = new Mock<IGenreRepository>();
			var movies = new Mock<IMovieRepository>();
			var unitOfWork = new Mock<IUnitOfWork>();

			unitOfWork.Setup(u => u.Genres).Returns(genres.Object);
			unitOfWork.Setup(u => u.Movies).Returns(movies.Object);

			genres.Setup(g => g.AnyAsync(1)).ReturnsAsync(false);

			var service = new MovieService(unitOfWork.Object);
			var dto = new MovieCreateDto { Title = "The Matrix", Year = 1999, GenreId = 1, Duration = 136 };

			// Act + Assert
			await Assert.ThrowsAsync<BadRequestException>(() => service.CreateMovieAsync(dto));

			// Nothing should be saved
			unitOfWork.Verify(u => u.CompleteAsync(), Times.Never);
		}
	}
}
