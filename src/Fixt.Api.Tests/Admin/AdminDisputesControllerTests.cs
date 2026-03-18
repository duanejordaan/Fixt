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

namespace Fixt.Api.Tests.Admin;

public class AdminDisputesControllerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<ICurrentUserService> _currentUserService;
    private readonly AdminDisputesController _controller;
    private readonly Guid _adminId = Guid.NewGuid();

    public AdminDisputesControllerTests()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
        _currentUserService = new Mock<ICurrentUserService>();
        _currentUserService.Setup(s => s.UserId).Returns(_adminId);
        var logger = new Mock<ILogger<AdminDisputesController>>();

        _controller = new AdminDisputesController(
            _unitOfWork.Object,
            _currentUserService.Object,
            logger.Object);
    }

    [Fact]
    public async Task AssignDispute_SetsAdminAndStatus()
    {
        // Arrange
        var disputeId = Guid.NewGuid();
        var dispute = new Dispute
        {
            Id = disputeId,
            Status = DisputeStatus.Open,
            Category = "Quality",
            Description = "Work not completed",
            JobId = Guid.NewGuid(),
            RaisedByUserId = Guid.NewGuid(),
        };
        _unitOfWork.Setup(u => u.Disputes.GetByIdAsync(disputeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(dispute);
        _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _controller.AssignDispute(
            disputeId,
            new AssignDisputeRequest(_adminId),
            CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        dispute.AssignedToAdminId.Should().Be(_adminId);
        dispute.Status.Should().Be(DisputeStatus.UnderReview);
        dispute.AssignedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task ResolveDispute_SetsResolutionFields()
    {
        // Arrange
        var disputeId = Guid.NewGuid();
        var dispute = new Dispute
        {
            Id = disputeId,
            Status = DisputeStatus.UnderReview,
            Category = "Payment",
            Description = "Payment not received",
            JobId = Guid.NewGuid(),
            RaisedByUserId = Guid.NewGuid(),
            AssignedToAdminId = _adminId,
        };
        _unitOfWork.Setup(u => u.Disputes.GetByIdAsync(disputeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(dispute);
        _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _controller.ResolveDispute(
            disputeId,
            new ResolveDisputeRequest("Refund issued", "Full refund of R5000"),
            CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        dispute.Status.Should().Be(DisputeStatus.Resolved);
        dispute.Resolution.Should().Be("Refund issued");
        dispute.ResolutionNotes.Should().Be("Full refund of R5000");
        dispute.ResolvedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task ResolveDispute_NotFound_Returns404()
    {
        // Arrange
        var disputeId = Guid.NewGuid();
        _unitOfWork.Setup(u => u.Disputes.GetByIdAsync(disputeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Dispute?)null);

        // Act
        var result = await _controller.ResolveDispute(
            disputeId,
            new ResolveDisputeRequest("Resolved", null),
            CancellationToken.None);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task GetDispute_ReturnsDetail()
    {
        // Arrange
        var disputeId = Guid.NewGuid();
        var jobId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var dispute = new Dispute
        {
            Id = disputeId,
            JobId = jobId,
            RaisedByUserId = userId,
            Category = "Quality",
            Description = "Poor workmanship",
            Status = DisputeStatus.Open,
            CreatedAt = DateTime.UtcNow,
        };
        _unitOfWork.Setup(u => u.Disputes.GetByIdAsync(disputeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(dispute);
        _unitOfWork.Setup(u => u.Jobs.GetByIdAsync(jobId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Job { Title = "Bathroom Renovation" });
        _unitOfWork.Setup(u => u.Users.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { FirstName = "Jane", LastName = "Smith" });

        // Act
        var result = await _controller.GetDispute(disputeId, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var detail = okResult.Value.Should().BeOfType<AdminDisputeDetailDto>().Subject;
        detail.JobTitle.Should().Be("Bathroom Renovation");
        detail.RaisedByName.Should().Be("Jane Smith");
        detail.Category.Should().Be("Quality");
    }
}
