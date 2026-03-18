using Fixt.Api.Controllers.Admin;
using Fixt.Application.DTOs.Admin;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Application.Interfaces.Services;
using Fixt.Domain.Entities;
using Fixt.Domain.Enums;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System.Linq.Expressions;

namespace Fixt.Api.Tests.Admin;

public class AdminJobsControllerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<ICurrentUserService> _currentUserService;
    private readonly AdminJobsController _controller;
    private readonly Guid _adminId = Guid.NewGuid();

    public AdminJobsControllerTests()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
        _currentUserService = new Mock<ICurrentUserService>();
        _currentUserService.Setup(s => s.UserId).Returns(_adminId);
        var logger = new Mock<ILogger<AdminJobsController>>();

        _controller = new AdminJobsController(
            _unitOfWork.Object,
            _currentUserService.Object,
            logger.Object);
    }

    [Fact]
    public async Task ForceCancel_SetsCancelledStatus()
    {
        // Arrange
        var jobId = Guid.NewGuid();
        var job = new Job
        {
            Id = jobId,
            Title = "Bathroom Reno",
            Status = JobStatus.InProgress,
            Description = "Full bathroom renovation",
            Category = "Renovation",
            Address = "123 Main St",
            City = "Cape Town",
            Province = "Western Cape",
            ClientProfileId = Guid.NewGuid(),
        };
        _unitOfWork.Setup(u => u.Jobs.GetByIdAsync(jobId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(job);
        _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _controller.ForceCancel(jobId, CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        job.Status.Should().Be(JobStatus.Cancelled);
    }

    [Fact]
    public async Task ForceCancel_NotFound_Returns404()
    {
        // Arrange
        _unitOfWork.Setup(u => u.Jobs.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Job?)null);

        // Act
        var result = await _controller.ForceCancel(Guid.NewGuid(), CancellationToken.None);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task GetJob_ReturnsDetailWithFlags()
    {
        // Arrange
        var jobId = Guid.NewGuid();
        var clientProfileId = Guid.NewGuid();
        var clientUserId = Guid.NewGuid();
        var job = new Job
        {
            Id = jobId,
            Title = "Kitchen Remodel",
            Description = "Full kitchen renovation",
            Category = "Renovation",
            Address = "456 Oak Ave",
            City = "Johannesburg",
            Province = "Gauteng",
            Status = JobStatus.InProgress,
            ClientProfileId = clientProfileId,
            CreatedAt = DateTime.UtcNow,
        };
        _unitOfWork.Setup(u => u.Jobs.GetByIdAsync(jobId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(job);
        _unitOfWork.Setup(u => u.ClientProfiles.GetByIdAsync(clientProfileId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ClientProfile { UserId = clientUserId });
        _unitOfWork.Setup(u => u.Users.GetByIdAsync(clientUserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { FirstName = "Bob", LastName = "Builder" });
        _unitOfWork.Setup(u => u.Quotes.CountAsync(
            It.IsAny<Expression<Func<Quote, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(3);
        _unitOfWork.Setup(u => u.EscrowAccounts.ExistsAsync(
            It.IsAny<Expression<Func<EscrowAccount, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _unitOfWork.Setup(u => u.Disputes.ExistsAsync(
            It.IsAny<Expression<Func<Dispute, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.GetJob(jobId, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var detail = okResult.Value.Should().BeOfType<AdminJobDetailDto>().Subject;
        detail.Title.Should().Be("Kitchen Remodel");
        detail.ClientName.Should().Be("Bob Builder");
        detail.QuoteCount.Should().Be(3);
        detail.HasEscrow.Should().BeTrue();
        detail.HasDispute.Should().BeFalse();
    }
}
