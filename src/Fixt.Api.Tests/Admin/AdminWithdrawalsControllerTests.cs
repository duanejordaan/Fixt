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

public class AdminWithdrawalsControllerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<ICurrentUserService> _currentUserService;
    private readonly AdminWithdrawalsController _controller;
    private readonly Guid _adminId = Guid.NewGuid();

    public AdminWithdrawalsControllerTests()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
        _currentUserService = new Mock<ICurrentUserService>();
        _currentUserService.Setup(s => s.UserId).Returns(_adminId);
        var logger = new Mock<ILogger<AdminWithdrawalsController>>();

        _controller = new AdminWithdrawalsController(
            _unitOfWork.Object,
            _currentUserService.Object,
            logger.Object);
    }

    [Fact]
    public async Task ApproveWithdrawal_SetsProcessingStatus()
    {
        // Arrange
        var payoutId = Guid.NewGuid();
        var payout = new Payout
        {
            Id = payoutId,
            Status = WithdrawalStatus.AwaitingApproval,
            Amount = 5000,
            WalletId = Guid.NewGuid(),
        };
        _unitOfWork.Setup(u => u.Payouts.GetByIdAsync(payoutId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(payout);
        _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _controller.ApproveWithdrawal(payoutId, CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        payout.Status.Should().Be(WithdrawalStatus.Processing);
        payout.ApprovedAt.Should().NotBeNull();
        payout.ApprovedBy.Should().Be(_adminId);
    }

    [Fact]
    public async Task ApproveWithdrawal_AlreadyProcessed_Returns400()
    {
        // Arrange
        var payoutId = Guid.NewGuid();
        var payout = new Payout
        {
            Id = payoutId,
            Status = WithdrawalStatus.Completed,
            Amount = 5000,
        };
        _unitOfWork.Setup(u => u.Payouts.GetByIdAsync(payoutId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(payout);

        // Act
        var result = await _controller.ApproveWithdrawal(payoutId, CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task RejectWithdrawal_RefundsWallet()
    {
        // Arrange
        var payoutId = Guid.NewGuid();
        var walletId = Guid.NewGuid();
        var payout = new Payout
        {
            Id = payoutId,
            Status = WithdrawalStatus.Pending,
            Amount = 3000,
            WalletId = walletId,
        };
        var wallet = new Wallet
        {
            Id = walletId,
            AvailableBalance = 7000,
            PendingBalance = 3000,
        };

        _unitOfWork.Setup(u => u.Payouts.GetByIdAsync(payoutId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(payout);
        _unitOfWork.Setup(u => u.Wallets.GetByIdAsync(walletId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(wallet);
        _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _controller.RejectWithdrawal(
            payoutId,
            new RejectWithdrawalRequest("Suspicious activity"),
            CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        payout.Status.Should().Be(WithdrawalStatus.Rejected);
        payout.FailureReason.Should().Be("Suspicious activity");
        wallet.AvailableBalance.Should().Be(10000); // 7000 + 3000 refund
        wallet.PendingBalance.Should().Be(0);        // 3000 - 3000
    }

    [Fact]
    public async Task RejectWithdrawal_NotFound_Returns404()
    {
        // Arrange
        _unitOfWork.Setup(u => u.Payouts.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Payout?)null);

        // Act
        var result = await _controller.RejectWithdrawal(
            Guid.NewGuid(),
            new RejectWithdrawalRequest("Test"),
            CancellationToken.None);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }
}
