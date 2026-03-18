using System.Linq.Expressions;
using Fixt.Application.Common;
using Fixt.Application.DTOs;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Application.Interfaces.Services;
using Fixt.Domain.Entities;
using Fixt.Domain.Enums;
using Fixt.Persistence.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace Fixt.Api.Tests.Milestones;

public class MilestoneServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<INotificationService> _notificationService;
    private readonly Mock<IDateTimeService> _dateTimeService;
    private readonly Mock<ILogger<MilestoneService>> _logger;
    private readonly MilestoneService _service;

    // Shared test data
    private readonly DateTime _now = new(2026, 2, 12, 10, 0, 0, DateTimeKind.Utc);
    private readonly Guid _clientUserId = Guid.NewGuid();
    private readonly Guid _tradieUserId = Guid.NewGuid();
    private readonly Guid _clientProfileId = Guid.NewGuid();
    private readonly Guid _tradieProfileId = Guid.NewGuid();
    private readonly Guid _jobId = Guid.NewGuid();
    private readonly Guid _quoteId = Guid.NewGuid();
    private readonly Guid _escrowId = Guid.NewGuid();
    private readonly Guid _walletId = Guid.NewGuid();

    public MilestoneServiceTests()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
        _notificationService = new Mock<INotificationService>();
        _dateTimeService = new Mock<IDateTimeService>();
        _logger = new Mock<ILogger<MilestoneService>>();

        _dateTimeService.Setup(d => d.UtcNow).Returns(_now);

        // Default notification setup to succeed
        _notificationService
            .Setup(n => n.CreateNotificationAsync(
                It.IsAny<Guid>(), It.IsAny<NotificationType>(), It.IsAny<string>(),
                It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<string?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(new NotificationDto(
                Guid.NewGuid(), NotificationType.SystemNotification, "t", "m",
                null, null, false, null, DateTime.UtcNow)));

        _service = new MilestoneService(
            _unitOfWork.Object,
            _notificationService.Object,
            _dateTimeService.Object,
            _logger.Object);
    }

    #region GetMilestonesByJobId Tests

    [Fact]
    public async Task GetMilestonesByJobId_ReturnsOrderedMilestones_WhenClientAccesses()
    {
        // Arrange
        var job = CreateTestJob();
        var milestones = CreateTestMilestones(3);

        SetupJobRepo(job);
        SetupMilestonesByJobId(milestones);

        // Act
        var result = await _service.GetMilestonesByJobIdAsync(_clientUserId, _jobId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(3);
        result.Value![0].Order.Should().Be(1);
        result.Value[1].Order.Should().Be(2);
        result.Value[2].Order.Should().Be(3);
    }

    [Fact]
    public async Task GetMilestonesByJobId_ReturnsOrderedMilestones_WhenTradieAccesses()
    {
        // Arrange
        var job = CreateTestJob();
        var milestones = CreateTestMilestones(2);

        SetupJobRepo(job);
        SetupMilestonesByJobId(milestones);

        // Act
        var result = await _service.GetMilestonesByJobIdAsync(_tradieUserId, _jobId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetMilestonesByJobId_Fails_WhenUnauthorizedUser()
    {
        // Arrange
        var job = CreateTestJob();
        SetupJobRepo(job);

        var randomUserId = Guid.NewGuid();

        // Act
        var result = await _service.GetMilestonesByJobIdAsync(randomUserId, _jobId);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("do not have access");
    }

    [Fact]
    public async Task GetMilestonesByJobId_Fails_WhenJobNotFound()
    {
        // Arrange
        _unitOfWork.Setup(u => u.Jobs.GetFullDetailsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Job?)null);

        // Act
        var result = await _service.GetMilestonesByJobIdAsync(_clientUserId, Guid.NewGuid());

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("Job not found");
    }

    #endregion

    #region StartMilestone Tests

    [Fact]
    public async Task StartMilestone_Succeeds_WhenFirstMilestoneAndPending()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone = CreateTestMilestone(1, MilestoneStatus.Pending);

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone);
        SetupMilestonesByJobId(new List<Milestone> { milestone });

        // Act
        var result = await _service.StartMilestoneAsync(_tradieUserId, milestone.Id);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be(MilestoneStatus.InProgress);
        result.Value.StartedAt.Should().Be(_now);
        _unitOfWork.Verify(u => u.Milestones.Update(It.Is<Milestone>(m =>
            m.Status == MilestoneStatus.InProgress && m.StartedAt == _now)), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task StartMilestone_Succeeds_WhenPreviousMilestoneIsReleased()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone1 = CreateTestMilestone(1, MilestoneStatus.Released);
        var milestone2 = CreateTestMilestone(2, MilestoneStatus.Pending);

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone2);
        SetupMilestonesByJobId(new List<Milestone> { milestone1, milestone2 });

        // Act
        var result = await _service.StartMilestoneAsync(_tradieUserId, milestone2.Id);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be(MilestoneStatus.InProgress);
    }

    [Fact]
    public async Task StartMilestone_Fails_WhenPreviousMilestoneNotCompleted()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone1 = CreateTestMilestone(1, MilestoneStatus.InProgress);
        var milestone2 = CreateTestMilestone(2, MilestoneStatus.Pending);

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone2);
        SetupMilestonesByJobId(new List<Milestone> { milestone1, milestone2 });

        // Act
        var result = await _service.StartMilestoneAsync(_tradieUserId, milestone2.Id);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("Previous milestone");
    }

    [Fact]
    public async Task StartMilestone_Fails_WhenNotPendingStatus()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone = CreateTestMilestone(1, MilestoneStatus.InProgress);

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone);

        // Act
        var result = await _service.StartMilestoneAsync(_tradieUserId, milestone.Id);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("Pending");
    }

    [Fact]
    public async Task StartMilestone_Fails_WhenJobNotInProgress()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.Accepted);
        var milestone = CreateTestMilestone(1, MilestoneStatus.Pending);

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone);

        // Act
        var result = await _service.StartMilestoneAsync(_tradieUserId, milestone.Id);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("in progress");
    }

    [Fact]
    public async Task StartMilestone_Fails_WhenNotTheAcceptedTradie()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone = CreateTestMilestone(1, MilestoneStatus.Pending);

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone);

        var randomUserId = Guid.NewGuid();

        // Act
        var result = await _service.StartMilestoneAsync(randomUserId, milestone.Id);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("accepted tradie");
    }

    [Fact]
    public async Task StartMilestone_NotifiesClient()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone = CreateTestMilestone(1, MilestoneStatus.Pending);

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone);
        SetupMilestonesByJobId(new List<Milestone> { milestone });

        // Act
        await _service.StartMilestoneAsync(_tradieUserId, milestone.Id);

        // Assert
        _notificationService.Verify(n => n.CreateNotificationAsync(
            _clientUserId,
            NotificationType.MilestoneStarted,
            It.IsAny<string>(),
            It.Is<string>(msg => msg.Contains(milestone.Title)),
            milestone.Id,
            "Milestone",
            It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region SubmitMilestone Tests

    [Fact]
    public async Task SubmitMilestone_Succeeds_WithEvidenceAndAutoApprovalDeadline()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone = CreateTestMilestone(1, MilestoneStatus.InProgress);

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone);

        var request = new SubmitMilestoneRequest(
            CompletionNotes: "Work completed as described.",
            EvidenceUrls: new List<string> { "https://storage/photo1.jpg", "https://storage/photo2.jpg" });

        // Act
        var result = await _service.SubmitMilestoneAsync(_tradieUserId, milestone.Id, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be(MilestoneStatus.SubmittedForReview);
        result.Value.SubmittedAt.Should().Be(_now);
        result.Value.AutoApprovalDeadline.Should().Be(_now.AddDays(7));
        result.Value.CompletionNotes.Should().Be("Work completed as described.");
        result.Value.EvidenceUrls.Should().HaveCount(2);
    }

    [Fact]
    public async Task SubmitMilestone_Succeeds_AfterRejection()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone = CreateTestMilestone(1, MilestoneStatus.Rejected);
        milestone.RejectionReason = "Previous rejection reason";
        milestone.RejectedAt = _now.AddDays(-1);

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone);

        var request = new SubmitMilestoneRequest(
            CompletionNotes: "Fixed the issues.",
            EvidenceUrls: null);

        // Act
        var result = await _service.SubmitMilestoneAsync(_tradieUserId, milestone.Id, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be(MilestoneStatus.SubmittedForReview);
        result.Value.RejectionReason.Should().BeNull(); // Previous rejection cleared
    }

    [Fact]
    public async Task SubmitMilestone_Fails_WhenNotInProgressOrRejected()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone = CreateTestMilestone(1, MilestoneStatus.Pending);

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone);

        var request = new SubmitMilestoneRequest("Notes");

        // Act
        var result = await _service.SubmitMilestoneAsync(_tradieUserId, milestone.Id, request);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("In Progress or Rejected");
    }

    [Fact]
    public async Task SubmitMilestone_Sets7DayAutoApprovalDeadline()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone = CreateTestMilestone(1, MilestoneStatus.InProgress);

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone);

        var request = new SubmitMilestoneRequest("Done");

        // Act
        var result = await _service.SubmitMilestoneAsync(_tradieUserId, milestone.Id, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.AutoApprovalDeadline.Should().Be(_now.AddDays(7));

        _unitOfWork.Verify(u => u.Milestones.Update(It.Is<Milestone>(m =>
            m.AutoApprovalDeadline == _now.AddDays(7))), Times.Once);
    }

    [Fact]
    public async Task SubmitMilestone_NotifiesClientWithDeadlineInfo()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone = CreateTestMilestone(1, MilestoneStatus.InProgress);

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone);

        var request = new SubmitMilestoneRequest("Done");

        // Act
        await _service.SubmitMilestoneAsync(_tradieUserId, milestone.Id, request);

        // Assert
        _notificationService.Verify(n => n.CreateNotificationAsync(
            _clientUserId,
            NotificationType.MilestoneSubmitted,
            It.IsAny<string>(),
            It.Is<string>(msg => msg.Contains("7 days") && msg.Contains("automatically approved")),
            milestone.Id,
            "Milestone",
            It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region ApproveMilestone Tests

    [Fact]
    public async Task ApproveMilestone_Succeeds_WithEscrowReleaseAndWalletCredit()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone = CreateTestMilestone(1, MilestoneStatus.SubmittedForReview, amount: 5000m);
        var escrow = CreateTestEscrow(10000m, 10000m, 10000m);
        var wallet = CreateTestWallet(0m);

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone);
        SetupMilestonesByJobId(new List<Milestone> { milestone });
        SetupEscrowForUpdate(escrow);
        SetupWalletForUpdate(wallet);
        SetupTransactionIdempotency(null); // No existing transaction

        _unitOfWork.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _unitOfWork.Setup(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var request = new ApproveMilestoneRequest("approve-key-1");

        // Act
        var result = await _service.ApproveMilestoneAsync(_clientUserId, milestone.Id, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be(MilestoneStatus.Released);
        result.Value.ApprovedAt.Should().Be(_now);
        result.Value.ReleasedAt.Should().Be(_now);
        result.Value.IsAutoApproved.Should().BeFalse();
        result.Value.AutoApprovalDeadline.Should().BeNull();

        // Verify escrow was debited
        _unitOfWork.Verify(u => u.EscrowAccounts.Update(It.Is<EscrowAccount>(e =>
            e.HeldAmount == 5000m && e.ReleasedAmount == 5000m)), Times.Once);

        // Verify wallet was credited
        _unitOfWork.Verify(u => u.Wallets.Update(It.Is<Wallet>(w =>
            w.AvailableBalance == 5000m && w.TotalEarnings == 5000m)), Times.Once);

        // Verify ledger transaction created
        _unitOfWork.Verify(u => u.Transactions.AddAsync(It.Is<Transaction>(t =>
            t.Type == TransactionType.EscrowRelease &&
            t.Amount == 5000m &&
            t.MilestoneId == milestone.Id &&
            t.ReferenceNumber.StartsWith("MSREL-")), It.IsAny<CancellationToken>()), Times.Once);

        // Verify DB transaction lifecycle
        _unitOfWork.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ApproveMilestone_IsIdempotent_WhenSameKeyUsedTwice()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone = CreateTestMilestone(1, MilestoneStatus.SubmittedForReview, amount: 5000m);

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone);

        // Simulate existing transaction (already processed)
        var existingTx = new Transaction { ReferenceNumber = $"MSREL-{milestone.Id}-approve-key-1", Amount = 5000m };
        SetupTransactionIdempotency(existingTx);

        _unitOfWork.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _unitOfWork.Setup(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var request = new ApproveMilestoneRequest("approve-key-1");

        // Act
        var result = await _service.ApproveMilestoneAsync(_clientUserId, milestone.Id, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        // Should NOT have created a new transaction
        _unitOfWork.Verify(u => u.Transactions.AddAsync(
            It.IsAny<Transaction>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ApproveMilestone_SetsJobToPendingCompletion_WhenAllMilestonesComplete()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone1 = CreateTestMilestone(1, MilestoneStatus.Released, amount: 3000m);
        var milestone2 = CreateTestMilestone(2, MilestoneStatus.SubmittedForReview, amount: 7000m);
        var escrow = CreateTestEscrow(10000m, 10000m, 7000m);
        var wallet = CreateTestWallet(3000m);

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone2);
        SetupMilestonesByJobId(new List<Milestone> { milestone1, milestone2 });
        SetupEscrowForUpdate(escrow);
        SetupWalletForUpdate(wallet);
        SetupTransactionIdempotency(null);

        _unitOfWork.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _unitOfWork.Setup(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var request = new ApproveMilestoneRequest("approve-final");

        // Act
        var result = await _service.ApproveMilestoneAsync(_clientUserId, milestone2.Id, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        _unitOfWork.Verify(u => u.Jobs.Update(It.Is<Job>(j =>
            j.Status == JobStatus.PendingCompletion)), Times.Once);
    }

    [Fact]
    public async Task ApproveMilestone_DoesNotSetPendingCompletion_WhenMilestonesRemain()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone1 = CreateTestMilestone(1, MilestoneStatus.SubmittedForReview, amount: 3000m);
        var milestone2 = CreateTestMilestone(2, MilestoneStatus.Pending, amount: 7000m);
        var escrow = CreateTestEscrow(10000m, 10000m, 10000m);
        var wallet = CreateTestWallet(0m);

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone1);
        SetupMilestonesByJobId(new List<Milestone> { milestone1, milestone2 });
        SetupEscrowForUpdate(escrow);
        SetupWalletForUpdate(wallet);
        SetupTransactionIdempotency(null);

        _unitOfWork.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _unitOfWork.Setup(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var request = new ApproveMilestoneRequest("approve-first");

        // Act
        var result = await _service.ApproveMilestoneAsync(_clientUserId, milestone1.Id, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        _unitOfWork.Verify(u => u.Jobs.Update(It.IsAny<Job>()), Times.Never);
    }

    [Fact]
    public async Task ApproveMilestone_Fails_WhenInsufficientEscrow()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone = CreateTestMilestone(1, MilestoneStatus.SubmittedForReview, amount: 10000m);
        var escrow = CreateTestEscrow(10000m, 10000m, 5000m); // Only 5000 held

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone);
        SetupEscrowForUpdate(escrow);
        SetupTransactionIdempotency(null);

        _unitOfWork.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _unitOfWork.Setup(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var request = new ApproveMilestoneRequest("approve-key");

        // Act
        var result = await _service.ApproveMilestoneAsync(_clientUserId, milestone.Id, request);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("Insufficient escrow");
    }

    [Fact]
    public async Task ApproveMilestone_Fails_WhenWalletFrozen()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone = CreateTestMilestone(1, MilestoneStatus.SubmittedForReview, amount: 5000m);
        var escrow = CreateTestEscrow(10000m, 10000m, 10000m);
        var wallet = CreateTestWallet(0m);
        wallet.IsFrozen = true;

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone);
        SetupEscrowForUpdate(escrow);
        SetupWalletForUpdate(wallet);
        SetupTransactionIdempotency(null);

        _unitOfWork.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _unitOfWork.Setup(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var request = new ApproveMilestoneRequest("approve-key");

        // Act
        var result = await _service.ApproveMilestoneAsync(_clientUserId, milestone.Id, request);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("frozen");
    }

    [Fact]
    public async Task ApproveMilestone_Fails_WhenClientIsNotJobOwner()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone = CreateTestMilestone(1, MilestoneStatus.SubmittedForReview);

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone);

        var randomUserId = Guid.NewGuid();
        var request = new ApproveMilestoneRequest("key");

        // Act
        var result = await _service.ApproveMilestoneAsync(randomUserId, milestone.Id, request);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("client");
    }

    [Fact]
    public async Task ApproveMilestone_Fails_WhenNotSubmittedForReview()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone = CreateTestMilestone(1, MilestoneStatus.InProgress);

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone);

        var request = new ApproveMilestoneRequest("key");

        // Act
        var result = await _service.ApproveMilestoneAsync(_clientUserId, milestone.Id, request);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("Submitted for Review");
    }

    [Fact]
    public async Task ApproveMilestone_NotifiesTradie()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone = CreateTestMilestone(1, MilestoneStatus.SubmittedForReview, amount: 5000m);
        var escrow = CreateTestEscrow(10000m, 10000m, 10000m);
        var wallet = CreateTestWallet(0m);

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone);
        SetupMilestonesByJobId(new List<Milestone> { milestone });
        SetupEscrowForUpdate(escrow);
        SetupWalletForUpdate(wallet);
        SetupTransactionIdempotency(null);

        _unitOfWork.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _unitOfWork.Setup(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var request = new ApproveMilestoneRequest("key");

        // Act
        await _service.ApproveMilestoneAsync(_clientUserId, milestone.Id, request);

        // Assert
        _notificationService.Verify(n => n.CreateNotificationAsync(
            _tradieUserId,
            NotificationType.MilestoneApproved,
            It.IsAny<string>(),
            It.Is<string>(msg => msg.Contains("approved") && msg.Contains("5")),
            wallet.Id,
            "Wallet",
            It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region RejectMilestone Tests

    [Fact]
    public async Task RejectMilestone_Succeeds_WithReasonAndClearsDeadline()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone = CreateTestMilestone(1, MilestoneStatus.SubmittedForReview);
        milestone.AutoApprovalDeadline = _now.AddDays(7);

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone);

        var request = new RejectMilestoneRequest("Work quality not acceptable, please redo tiling.");

        // Act
        var result = await _service.RejectMilestoneAsync(_clientUserId, milestone.Id, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be(MilestoneStatus.Rejected);
        result.Value.RejectedAt.Should().Be(_now);
        result.Value.RejectionReason.Should().Be("Work quality not acceptable, please redo tiling.");
        result.Value.AutoApprovalDeadline.Should().BeNull(); // Deadline cleared

        _unitOfWork.Verify(u => u.Milestones.Update(It.Is<Milestone>(m =>
            m.Status == MilestoneStatus.Rejected &&
            m.AutoApprovalDeadline == null)), Times.Once);
    }

    [Fact]
    public async Task RejectMilestone_Fails_WhenNotSubmittedForReview()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone = CreateTestMilestone(1, MilestoneStatus.InProgress);

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone);

        var request = new RejectMilestoneRequest("reason");

        // Act
        var result = await _service.RejectMilestoneAsync(_clientUserId, milestone.Id, request);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("Submitted for Review");
    }

    [Fact]
    public async Task RejectMilestone_NotifiesTradieWithReason()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone = CreateTestMilestone(1, MilestoneStatus.SubmittedForReview);

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone);

        var request = new RejectMilestoneRequest("Not up to standard");

        // Act
        await _service.RejectMilestoneAsync(_clientUserId, milestone.Id, request);

        // Assert
        _notificationService.Verify(n => n.CreateNotificationAsync(
            _tradieUserId,
            NotificationType.MilestoneRejected,
            It.IsAny<string>(),
            It.Is<string>(msg => msg.Contains("Not up to standard")),
            milestone.Id,
            "Milestone",
            It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region ProcessAutoApprovals Tests

    [Fact]
    public async Task ProcessAutoApprovals_ApprovesOverdueMilestones()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone = CreateTestMilestone(1, MilestoneStatus.SubmittedForReview, amount: 5000m);
        milestone.AutoApprovalDeadline = _now.AddDays(-1); // Past deadline

        var overdueList = new List<Milestone> { milestone };

        _unitOfWork.Setup(u => u.Milestones.FindAsync(
            It.IsAny<Expression<Func<Milestone, bool>>>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(overdueList);

        // Setup for internal approve call
        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone);
        SetupMilestonesByJobId(new List<Milestone> { milestone });

        var escrow = CreateTestEscrow(10000m, 10000m, 10000m);
        var wallet = CreateTestWallet(0m);
        SetupEscrowForUpdate(escrow);
        SetupWalletForUpdate(wallet);
        SetupTransactionIdempotency(null);

        _unitOfWork.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _unitOfWork.Setup(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        // Act
        var result = await _service.ProcessAutoApprovalsAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(1);
    }

    [Fact]
    public async Task ProcessAutoApprovals_SetsAutoApprovedFlag()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone = CreateTestMilestone(1, MilestoneStatus.SubmittedForReview, amount: 5000m);
        milestone.AutoApprovalDeadline = _now.AddDays(-1);

        _unitOfWork.Setup(u => u.Milestones.FindAsync(
            It.IsAny<Expression<Func<Milestone, bool>>>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Milestone> { milestone });

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone);
        SetupMilestonesByJobId(new List<Milestone> { milestone });

        var escrow = CreateTestEscrow(10000m, 10000m, 10000m);
        var wallet = CreateTestWallet(0m);
        SetupEscrowForUpdate(escrow);
        SetupWalletForUpdate(wallet);
        SetupTransactionIdempotency(null);

        _unitOfWork.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _unitOfWork.Setup(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        // Act
        await _service.ProcessAutoApprovalsAsync();

        // Assert
        _unitOfWork.Verify(u => u.Milestones.Update(It.Is<Milestone>(m =>
            m.IsAutoApproved == true)), Times.Once);
    }

    [Fact]
    public async Task ProcessAutoApprovals_NotifiesBothTradieAndClient()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone = CreateTestMilestone(1, MilestoneStatus.SubmittedForReview, amount: 5000m);
        milestone.AutoApprovalDeadline = _now.AddDays(-1);

        _unitOfWork.Setup(u => u.Milestones.FindAsync(
            It.IsAny<Expression<Func<Milestone, bool>>>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Milestone> { milestone });

        SetupJobRepo(job);
        SetupMilestoneGetWithTransactions(milestone);
        SetupMilestonesByJobId(new List<Milestone> { milestone });

        var escrow = CreateTestEscrow(10000m, 10000m, 10000m);
        var wallet = CreateTestWallet(0m);
        SetupEscrowForUpdate(escrow);
        SetupWalletForUpdate(wallet);
        SetupTransactionIdempotency(null);

        _unitOfWork.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _unitOfWork.Setup(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        // Act
        await _service.ProcessAutoApprovalsAsync();

        // Assert - tradie gets auto-approved notification
        _notificationService.Verify(n => n.CreateNotificationAsync(
            _tradieUserId,
            NotificationType.MilestoneAutoApproved,
            It.IsAny<string>(),
            It.Is<string>(msg => msg.Contains("automatically approved")),
            It.IsAny<Guid?>(),
            It.IsAny<string?>(),
            It.IsAny<CancellationToken>()), Times.Once);

        // Assert - client also gets auto-approved notification
        _notificationService.Verify(n => n.CreateNotificationAsync(
            _clientUserId,
            NotificationType.MilestoneAutoApproved,
            It.IsAny<string>(),
            It.Is<string>(msg => msg.Contains("automatically approved")),
            It.IsAny<Guid?>(),
            It.IsAny<string?>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ProcessAutoApprovals_ReturnsZero_WhenNoOverdueMilestones()
    {
        // Arrange
        _unitOfWork.Setup(u => u.Milestones.FindAsync(
            It.IsAny<Expression<Func<Milestone, bool>>>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Milestone>());

        // Act
        var result = await _service.ProcessAutoApprovalsAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(0);
    }

    [Fact]
    public async Task ProcessAutoApprovals_ContinuesProcessing_WhenOneFails()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestone1 = CreateTestMilestone(1, MilestoneStatus.SubmittedForReview, amount: 3000m);
        milestone1.AutoApprovalDeadline = _now.AddDays(-1);
        var milestone2 = CreateTestMilestone(2, MilestoneStatus.SubmittedForReview, amount: 7000m);
        milestone2.AutoApprovalDeadline = _now.AddDays(-1);

        _unitOfWork.Setup(u => u.Milestones.FindAsync(
            It.IsAny<Expression<Func<Milestone, bool>>>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Milestone> { milestone1, milestone2 });

        // milestone1 will fail (no job setup returns null first time for milestone1)
        // But we need to be more sophisticated - let the first fail and second succeed
        var callCount = 0;
        _unitOfWork.Setup(u => u.Milestones.GetWithTransactionsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid id, CancellationToken _) =>
            {
                callCount++;
                if (id == milestone1.Id && callCount <= 1)
                    return null; // First milestone lookup fails
                if (id == milestone2.Id)
                    return milestone2;
                return null;
            });

        SetupJobRepo(job);
        SetupMilestonesByJobId(new List<Milestone> { milestone1, milestone2 });

        var escrow = CreateTestEscrow(10000m, 10000m, 10000m);
        var wallet = CreateTestWallet(0m);
        SetupEscrowForUpdate(escrow);
        SetupWalletForUpdate(wallet);
        SetupTransactionIdempotency(null);

        _unitOfWork.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _unitOfWork.Setup(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        // Act
        var result = await _service.ProcessAutoApprovalsAsync();

        // Assert - should have processed at least some, and not thrown
        result.IsSuccess.Should().BeTrue();
    }

    #endregion

    #region GetMilestoneProgress Tests

    [Fact]
    public async Task GetMilestoneProgress_ReturnsCorrectSummary()
    {
        // Arrange
        var job = CreateTestJob(JobStatus.InProgress);
        var milestones = new List<Milestone>
        {
            CreateTestMilestone(1, MilestoneStatus.Released, amount: 3000m),
            CreateTestMilestone(2, MilestoneStatus.Approved, amount: 2000m),
            CreateTestMilestone(3, MilestoneStatus.SubmittedForReview, amount: 2500m),
            CreateTestMilestone(4, MilestoneStatus.Pending, amount: 2500m),
        };

        SetupJobRepo(job);
        SetupMilestonesByJobId(milestones);

        // Act
        var result = await _service.GetMilestoneProgressAsync(_clientUserId, _jobId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var progress = result.Value!;
        progress.TotalMilestones.Should().Be(4);
        progress.ReleasedCount.Should().Be(1);
        progress.ApprovedCount.Should().Be(1);
        progress.SubmittedCount.Should().Be(1);
        progress.PendingCount.Should().Be(1);
        progress.TotalAmount.Should().Be(10000m);
        progress.ReleasedAmount.Should().Be(5000m); // Released + Approved
        progress.PendingAmount.Should().Be(5000m);
        progress.AllCompleted.Should().BeFalse();
    }

    #endregion

    #region Test Helpers

    private Job CreateTestJob(JobStatus status = JobStatus.InProgress)
    {
        return new Job
        {
            Id = _jobId,
            Title = "Fix Bathroom Plumbing",
            Status = status,
            ClientProfileId = _clientProfileId,
            ClientProfile = new ClientProfile
            {
                Id = _clientProfileId,
                UserId = _clientUserId,
                User = new User { Id = _clientUserId, FirstName = "Test", LastName = "Client" }
            },
            AcceptedQuoteId = _quoteId,
            AcceptedQuote = new Quote
            {
                Id = _quoteId,
                TradieProfileId = _tradieProfileId,
                TradieProfile = new TradieProfile
                {
                    Id = _tradieProfileId,
                    UserId = _tradieUserId,
                    User = new User { Id = _tradieUserId, FirstName = "Test", LastName = "Tradie" }
                },
                Amount = 10000m,
                Description = "Full bathroom plumbing fix"
            }
        };
    }

    private Milestone CreateTestMilestone(int order, MilestoneStatus status, decimal amount = 5000m)
    {
        return new Milestone
        {
            Id = Guid.NewGuid(),
            JobId = _jobId,
            QuoteId = _quoteId,
            Order = order,
            Title = $"Milestone {order}",
            Description = $"Description for milestone {order}",
            Amount = amount,
            Status = status,
            CreatedAt = _now.AddDays(-10)
        };
    }

    private List<Milestone> CreateTestMilestones(int count)
    {
        var milestones = new List<Milestone>();
        for (int i = 1; i <= count; i++)
        {
            milestones.Add(CreateTestMilestone(i, MilestoneStatus.Pending, 10000m / count));
        }
        return milestones;
    }

    private EscrowAccount CreateTestEscrow(decimal total, decimal funded, decimal held)
    {
        return new EscrowAccount
        {
            Id = _escrowId,
            JobId = _jobId,
            TotalAmount = total,
            FundedAmount = funded,
            HeldAmount = held,
            ReleasedAmount = funded - held,
            RefundedAmount = 0
        };
    }

    private Wallet CreateTestWallet(decimal available)
    {
        return new Wallet
        {
            Id = _walletId,
            TradieProfileId = _tradieProfileId,
            AvailableBalance = available,
            PendingBalance = 0,
            TotalEarnings = available,
            TotalWithdrawals = 0,
            IsFrozen = false
        };
    }

    private void SetupJobRepo(Job job)
    {
        _unitOfWork.Setup(u => u.Jobs.GetFullDetailsAsync(job.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(job);
    }

    private void SetupMilestoneGetWithTransactions(Milestone milestone)
    {
        _unitOfWork.Setup(u => u.Milestones.GetWithTransactionsAsync(milestone.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(milestone);
    }

    private void SetupMilestonesByJobId(IReadOnlyList<Milestone> milestones)
    {
        _unitOfWork.Setup(u => u.Milestones.GetByJobIdAsync(_jobId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(milestones);
    }

    private void SetupEscrowForUpdate(EscrowAccount escrow)
    {
        _unitOfWork.Setup(u => u.EscrowAccounts.GetByJobIdForUpdateAsync(_jobId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(escrow);
    }

    private void SetupWalletForUpdate(Wallet wallet)
    {
        _unitOfWork.Setup(u => u.Wallets.GetByTradieIdAsync(_tradieProfileId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(wallet);
        _unitOfWork.Setup(u => u.Wallets.GetForUpdateAsync(wallet.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(wallet);
    }

    private void SetupTransactionIdempotency(Transaction? existingTransaction)
    {
        _unitOfWork.Setup(u => u.Transactions.GetByReferenceAsync(
            It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingTransaction);
    }

    #endregion
}
