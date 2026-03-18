using System.Security.Claims;
using Fixt.Api.Controllers;
using Fixt.Application.Common;
using Fixt.Application.DTOs;
using Fixt.Application.Interfaces.Services;
using Fixt.Domain.Enums;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace Fixt.Api.Tests.Milestones;

public class MilestoneControllerTests
{
    private readonly Mock<IMilestoneService> _milestoneService;
    private readonly MilestoneController _controller;
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _jobId = Guid.NewGuid();
    private readonly Guid _milestoneId = Guid.NewGuid();

    public MilestoneControllerTests()
    {
        _milestoneService = new Mock<IMilestoneService>();
        var logger = new Mock<ILogger<MilestoneController>>();

        _controller = new MilestoneController(_milestoneService.Object, logger.Object);
        SetupAuthenticatedUser(_userId);
    }

    #region GetMilestones Tests

    [Fact]
    public async Task GetMilestones_ReturnsOk_WithMilestoneList()
    {
        // Arrange
        var milestones = new List<MilestoneDetailDto>
        {
            CreateMilestoneDetailDto(1, MilestoneStatus.Released),
            CreateMilestoneDetailDto(2, MilestoneStatus.InProgress),
            CreateMilestoneDetailDto(3, MilestoneStatus.Pending),
        };

        _milestoneService.Setup(s => s.GetMilestonesByJobIdAsync(
            _userId, _jobId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success<IReadOnlyList<MilestoneDetailDto>>(milestones));

        // Act
        var result = await _controller.GetMilestones(_jobId, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var data = okResult.Value.Should().BeAssignableTo<IReadOnlyList<MilestoneDetailDto>>().Subject;
        data.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetMilestones_ReturnsNotFound_WhenJobNotFound()
    {
        // Arrange
        _milestoneService.Setup(s => s.GetMilestonesByJobIdAsync(
            _userId, _jobId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<IReadOnlyList<MilestoneDetailDto>>("Job not found."));

        // Act
        var result = await _controller.GetMilestones(_jobId, CancellationToken.None);

        // Assert
        var notFoundResult = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var error = notFoundResult.Value.Should().BeOfType<ErrorResponse>().Subject;
        error.Message.Should().Contain("not found");
    }

    [Fact]
    public async Task GetMilestones_ReturnsBadRequest_WhenAccessDenied()
    {
        // Arrange
        _milestoneService.Setup(s => s.GetMilestonesByJobIdAsync(
            _userId, _jobId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<IReadOnlyList<MilestoneDetailDto>>("You do not have access."));

        // Act
        var result = await _controller.GetMilestones(_jobId, CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
    }

    #endregion

    #region GetMilestoneProgress Tests

    [Fact]
    public async Task GetMilestoneProgress_ReturnsOk_WithProgressSummary()
    {
        // Arrange
        var progress = new MilestoneProgressDto(
            JobId: _jobId,
            TotalMilestones: 3,
            PendingCount: 1,
            InProgressCount: 1,
            SubmittedCount: 0,
            ApprovedCount: 0,
            ReleasedCount: 1,
            RejectedCount: 0,
            TotalAmount: 15000m,
            ReleasedAmount: 5000m,
            PendingAmount: 10000m,
            AllCompleted: false);

        _milestoneService.Setup(s => s.GetMilestoneProgressAsync(
            _userId, _jobId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(progress));

        // Act
        var result = await _controller.GetMilestoneProgress(_jobId, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var data = okResult.Value.Should().BeOfType<MilestoneProgressDto>().Subject;
        data.TotalMilestones.Should().Be(3);
        data.ReleasedAmount.Should().Be(5000m);
    }

    #endregion

    #region GetMilestone Tests

    [Fact]
    public async Task GetMilestone_ReturnsOk_WithMilestoneDetail()
    {
        // Arrange
        var dto = CreateMilestoneDetailDto(1, MilestoneStatus.InProgress);

        _milestoneService.Setup(s => s.GetMilestoneByIdAsync(
            _userId, _milestoneId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(dto));

        // Act
        var result = await _controller.GetMilestone(_milestoneId, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeOfType<MilestoneDetailDto>();
    }

    [Fact]
    public async Task GetMilestone_ReturnsNotFound_WhenMilestoneNotFound()
    {
        // Arrange
        _milestoneService.Setup(s => s.GetMilestoneByIdAsync(
            _userId, _milestoneId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<MilestoneDetailDto>("Milestone not found."));

        // Act
        var result = await _controller.GetMilestone(_milestoneId, CancellationToken.None);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    #endregion

    #region StartMilestone Tests

    [Fact]
    public async Task StartMilestone_ReturnsOk_WhenSuccessful()
    {
        // Arrange
        var dto = CreateMilestoneDetailDto(1, MilestoneStatus.InProgress);

        _milestoneService.Setup(s => s.StartMilestoneAsync(
            _userId, _milestoneId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(dto));

        // Act
        var result = await _controller.StartMilestone(_milestoneId, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var data = okResult.Value.Should().BeOfType<MilestoneDetailDto>().Subject;
        data.Status.Should().Be(MilestoneStatus.InProgress);
    }

    [Fact]
    public async Task StartMilestone_ReturnsBadRequest_WhenValidationFails()
    {
        // Arrange
        _milestoneService.Setup(s => s.StartMilestoneAsync(
            _userId, _milestoneId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<MilestoneDetailDto>("Previous milestone must be approved first."));

        // Act
        var result = await _controller.StartMilestone(_milestoneId, CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
    }

    #endregion

    #region SubmitMilestone Tests

    [Fact]
    public async Task SubmitMilestone_ReturnsOk_WithAutoApprovalDeadline()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var dto = CreateMilestoneDetailDto(1, MilestoneStatus.SubmittedForReview);

        _milestoneService.Setup(s => s.SubmitMilestoneAsync(
            _userId, _milestoneId, It.IsAny<SubmitMilestoneRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(dto));

        var request = new SubmitMilestoneRequest("Work completed", new List<string> { "https://photo.url" });

        // Act
        var result = await _controller.SubmitMilestone(_milestoneId, request, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var data = okResult.Value.Should().BeOfType<MilestoneDetailDto>().Subject;
        data.Status.Should().Be(MilestoneStatus.SubmittedForReview);
    }

    [Fact]
    public async Task SubmitMilestone_ReturnsBadRequest_WhenNotInProgress()
    {
        // Arrange
        _milestoneService.Setup(s => s.SubmitMilestoneAsync(
            _userId, _milestoneId, It.IsAny<SubmitMilestoneRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<MilestoneDetailDto>("Milestone must be In Progress or Rejected."));

        var request = new SubmitMilestoneRequest("Notes");

        // Act
        var result = await _controller.SubmitMilestone(_milestoneId, request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
    }

    #endregion

    #region ApproveMilestone Tests

    [Fact]
    public async Task ApproveMilestone_ReturnsOk_WhenApproved()
    {
        // Arrange
        var dto = CreateMilestoneDetailDto(1, MilestoneStatus.Released);

        _milestoneService.Setup(s => s.ApproveMilestoneAsync(
            _userId, _milestoneId, It.IsAny<ApproveMilestoneRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(dto));

        var request = new ApproveMilestoneRequest("approve-key-1");

        // Act
        var result = await _controller.ApproveMilestone(_milestoneId, request, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var data = okResult.Value.Should().BeOfType<MilestoneDetailDto>().Subject;
        data.Status.Should().Be(MilestoneStatus.Released);
    }

    [Fact]
    public async Task ApproveMilestone_ReturnsBadRequest_WhenInsufficientEscrow()
    {
        // Arrange
        _milestoneService.Setup(s => s.ApproveMilestoneAsync(
            _userId, _milestoneId, It.IsAny<ApproveMilestoneRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<MilestoneDetailDto>("Insufficient escrow held amount."));

        var request = new ApproveMilestoneRequest("key");

        // Act
        var result = await _controller.ApproveMilestone(_milestoneId, request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task ApproveMilestone_PassesIdempotencyKeyToService()
    {
        // Arrange
        var dto = CreateMilestoneDetailDto(1, MilestoneStatus.Released);
        _milestoneService.Setup(s => s.ApproveMilestoneAsync(
            _userId, _milestoneId, It.IsAny<ApproveMilestoneRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(dto));

        var request = new ApproveMilestoneRequest("my-unique-key-123");

        // Act
        await _controller.ApproveMilestone(_milestoneId, request, CancellationToken.None);

        // Assert
        _milestoneService.Verify(s => s.ApproveMilestoneAsync(
            _userId,
            _milestoneId,
            It.Is<ApproveMilestoneRequest>(r => r.IdempotencyKey == "my-unique-key-123"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region RejectMilestone Tests

    [Fact]
    public async Task RejectMilestone_ReturnsOk_WhenRejected()
    {
        // Arrange
        var dto = CreateMilestoneDetailDto(1, MilestoneStatus.Rejected);

        _milestoneService.Setup(s => s.RejectMilestoneAsync(
            _userId, _milestoneId, It.IsAny<RejectMilestoneRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(dto));

        var request = new RejectMilestoneRequest("Not up to standard");

        // Act
        var result = await _controller.RejectMilestone(_milestoneId, request, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var data = okResult.Value.Should().BeOfType<MilestoneDetailDto>().Subject;
        data.Status.Should().Be(MilestoneStatus.Rejected);
    }

    [Fact]
    public async Task RejectMilestone_ReturnsBadRequest_WhenNotSubmitted()
    {
        // Arrange
        _milestoneService.Setup(s => s.RejectMilestoneAsync(
            _userId, _milestoneId, It.IsAny<RejectMilestoneRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<MilestoneDetailDto>("Milestone must be Submitted for Review."));

        var request = new RejectMilestoneRequest("reason");

        // Act
        var result = await _controller.RejectMilestone(_milestoneId, request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
    }

    #endregion

    #region Unauthorized Tests

    [Fact]
    public async Task AllEndpoints_ReturnUnauthorized_WhenNoUser()
    {
        // Arrange - set up controller with no user claims
        var controller = new MilestoneController(
            _milestoneService.Object,
            new Mock<ILogger<MilestoneController>>().Object);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity()) // No claims
            }
        };

        // Act & Assert
        var r1 = await controller.GetMilestones(_jobId, CancellationToken.None);
        r1.Should().BeOfType<UnauthorizedObjectResult>();

        var r2 = await controller.GetMilestoneProgress(_jobId, CancellationToken.None);
        r2.Should().BeOfType<UnauthorizedObjectResult>();

        var r3 = await controller.GetMilestone(_milestoneId, CancellationToken.None);
        r3.Should().BeOfType<UnauthorizedObjectResult>();

        var r4 = await controller.StartMilestone(_milestoneId, CancellationToken.None);
        r4.Should().BeOfType<UnauthorizedObjectResult>();

        var r5 = await controller.SubmitMilestone(_milestoneId, new SubmitMilestoneRequest("n"), CancellationToken.None);
        r5.Should().BeOfType<UnauthorizedObjectResult>();

        var r6 = await controller.ApproveMilestone(_milestoneId, new ApproveMilestoneRequest("k"), CancellationToken.None);
        r6.Should().BeOfType<UnauthorizedObjectResult>();

        var r7 = await controller.RejectMilestone(_milestoneId, new RejectMilestoneRequest("r"), CancellationToken.None);
        r7.Should().BeOfType<UnauthorizedObjectResult>();
    }

    #endregion

    #region Helpers

    private void SetupAuthenticatedUser(Guid userId)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString())
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };
    }

    private MilestoneDetailDto CreateMilestoneDetailDto(int order, MilestoneStatus status)
    {
        return new MilestoneDetailDto(
            Id: _milestoneId,
            JobId: _jobId,
            JobTitle: "Test Job",
            QuoteId: Guid.NewGuid(),
            Order: order,
            Title: $"Milestone {order}",
            Description: $"Description {order}",
            Amount: 5000m,
            Status: status,
            DueDate: null,
            StartedAt: status >= MilestoneStatus.InProgress ? DateTime.UtcNow.AddDays(-5) : null,
            SubmittedAt: status >= MilestoneStatus.SubmittedForReview ? DateTime.UtcNow.AddDays(-2) : null,
            ApprovedAt: status >= MilestoneStatus.Approved ? DateTime.UtcNow.AddDays(-1) : null,
            RejectedAt: status == MilestoneStatus.Rejected ? DateTime.UtcNow.AddDays(-1) : null,
            ReleasedAt: status == MilestoneStatus.Released ? DateTime.UtcNow : null,
            AutoApprovalDeadline: status == MilestoneStatus.SubmittedForReview ? DateTime.UtcNow.AddDays(7) : null,
            IsAutoApproved: false,
            CompletionNotes: status >= MilestoneStatus.SubmittedForReview ? "Completed" : null,
            RejectionReason: status == MilestoneStatus.Rejected ? "Needs rework" : null,
            EvidenceUrls: status >= MilestoneStatus.SubmittedForReview
                ? new List<string> { "https://storage/photo.jpg" }
                : null,
            CreatedAt: DateTime.UtcNow.AddDays(-10));
    }

    #endregion
}
