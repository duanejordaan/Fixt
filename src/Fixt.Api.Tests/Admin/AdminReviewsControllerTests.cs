using System.Linq.Expressions;
using Fixt.Api.Controllers.Admin;
using Fixt.Application.DTOs.Admin;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Application.Interfaces.Services;
using Fixt.Domain.Entities;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace Fixt.Api.Tests.Admin;

public class AdminReviewsControllerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<ICurrentUserService> _currentUserService;
    private readonly AdminReviewsController _controller;

    public AdminReviewsControllerTests()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
        _currentUserService = new Mock<ICurrentUserService>();
        _currentUserService.Setup(s => s.UserId).Returns(Guid.NewGuid());
        var logger = new Mock<ILogger<AdminReviewsController>>();

        _controller = new AdminReviewsController(
            _unitOfWork.Object,
            _currentUserService.Object,
            logger.Object);
    }

    [Fact]
    public async Task HideReview_SetsIsVisibleFalse()
    {
        // Arrange
        var reviewId = Guid.NewGuid();
        var review = new Review { Id = reviewId, IsVisible = true, Rating = 5 };
        _unitOfWork.Setup(u => u.Reviews.GetByIdAsync(reviewId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);
        _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _controller.HideReview(reviewId, CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        review.IsVisible.Should().BeFalse();
        _unitOfWork.Verify(u => u.Reviews.Update(review), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ShowReview_SetsIsVisibleTrue()
    {
        // Arrange
        var reviewId = Guid.NewGuid();
        var review = new Review { Id = reviewId, IsVisible = false, Rating = 3 };
        _unitOfWork.Setup(u => u.Reviews.GetByIdAsync(reviewId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);
        _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _controller.ShowReview(reviewId, CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        review.IsVisible.Should().BeTrue();
    }

    [Fact]
    public async Task HideReview_NotFound_Returns404()
    {
        // Arrange
        var reviewId = Guid.NewGuid();
        _unitOfWork.Setup(u => u.Reviews.GetByIdAsync(reviewId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Review?)null);

        // Act
        var result = await _controller.HideReview(reviewId, CancellationToken.None);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task GetReviews_ReturnsPagedResult()
    {
        // Arrange
        var reviews = new List<Review>
        {
            new() { Id = Guid.NewGuid(), Rating = 5, IsVisible = true, JobId = Guid.NewGuid(),
                     ClientProfileId = Guid.NewGuid(), TradieProfileId = Guid.NewGuid(), CreatedAt = DateTime.UtcNow },
            new() { Id = Guid.NewGuid(), Rating = 2, IsVisible = false, JobId = Guid.NewGuid(),
                     ClientProfileId = Guid.NewGuid(), TradieProfileId = Guid.NewGuid(), CreatedAt = DateTime.UtcNow },
        };
        _unitOfWork.Setup(u => u.Reviews.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(reviews);
        _unitOfWork.Setup(u => u.Jobs.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Job { Title = "Test Job" });
        _unitOfWork.Setup(u => u.ClientProfiles.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ClientProfile { UserId = Guid.NewGuid() });
        _unitOfWork.Setup(u => u.Users.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { FirstName = "Test", LastName = "User" });
        _unitOfWork.Setup(u => u.TradieProfiles.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TradieProfile { BusinessName = "Test Business" });

        // Act
        var result = await _controller.GetReviews(page: 1, pageSize: 20, cancellationToken: CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var paged = okResult.Value.Should().BeOfType<AdminPagedResult<AdminReviewListDto>>().Subject;
        paged.TotalCount.Should().Be(2);
        paged.Items.Should().HaveCount(2);
    }
}
