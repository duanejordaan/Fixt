using System.Linq.Expressions;
using Fixt.Api.Controllers.Admin;
using Fixt.Application.DTOs.Admin;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Domain.Common;
using Fixt.Domain.Entities;
using Fixt.Domain.Enums;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace Fixt.Api.Tests.Admin;

public class AdminDashboardControllerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<UserManager<IdentityUser>> _userManager;
    private readonly Mock<RoleManager<IdentityRole>> _roleManager;
    private readonly AdminDashboardController _controller;

    public AdminDashboardControllerTests()
    {
        _unitOfWork = new Mock<IUnitOfWork>();

        var userStore = new Mock<IUserStore<IdentityUser>>();
        _userManager = new Mock<UserManager<IdentityUser>>(
            userStore.Object, null!, null!, null!, null!, null!, null!, null!, null!);

        var roleStore = new Mock<IRoleStore<IdentityRole>>();
        _roleManager = new Mock<RoleManager<IdentityRole>>(
            roleStore.Object, null!, null!, null!, null!);

        var logger = new Mock<ILogger<AdminDashboardController>>();

        _controller = new AdminDashboardController(
            _unitOfWork.Object,
            _userManager.Object,
            _roleManager.Object,
            logger.Object);
    }

    [Fact]
    public async Task GetStats_ReturnsCorrectCounts()
    {
        // Arrange
        var mockUsers = new Mock<IUserRepository>();
        mockUsers.Setup(r => r.CountAsync(null, It.IsAny<CancellationToken>())).ReturnsAsync(10);
        _unitOfWork.Setup(u => u.Users).Returns(mockUsers.Object);

        var mockClients = new Mock<IClientProfileRepository>();
        mockClients.Setup(r => r.CountAsync(null, It.IsAny<CancellationToken>())).ReturnsAsync(5);
        _unitOfWork.Setup(u => u.ClientProfiles).Returns(mockClients.Object);

        var mockTradies = new Mock<ITradieProfileRepository>();
        // Setup with predicate first (for pending verifications count), then null (for total count)
        mockTradies.Setup(r => r.CountAsync(It.IsAny<Expression<Func<TradieProfile, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        mockTradies.Setup(r => r.CountAsync(null, It.IsAny<CancellationToken>())).ReturnsAsync(3);
        _unitOfWork.Setup(u => u.TradieProfiles).Returns(mockTradies.Object);

        var mockSubs = new Mock<ISubcontractorProfileRepository>();
        mockSubs.Setup(r => r.CountAsync(null, It.IsAny<CancellationToken>())).ReturnsAsync(2);
        _unitOfWork.Setup(u => u.SubcontractorProfiles).Returns(mockSubs.Object);

        _roleManager.Setup(r => r.FindByNameAsync("Admin"))
            .ReturnsAsync(new IdentityRole("Admin"));
        _userManager.Setup(u => u.GetUsersInRoleAsync("Admin"))
            .ReturnsAsync(new List<IdentityUser> { new() });

        var mockJobs = new Mock<IJobRepository>();
        mockJobs.Setup(r => r.CountAsync(It.IsAny<Expression<Func<Job, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(5);
        mockJobs.Setup(r => r.CountAsync(null, It.IsAny<CancellationToken>())).ReturnsAsync(20);
        _unitOfWork.Setup(u => u.Jobs).Returns(mockJobs.Object);

        var mockEscrow = new Mock<IEscrowAccountRepository>();
        mockEscrow.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<EscrowAccount>
            {
                CreateEscrow(1000),
                CreateEscrow(2000),
            });
        _unitOfWork.Setup(u => u.EscrowAccounts).Returns(mockEscrow.Object);

        var mockDisputes = new Mock<IDisputeRepository>();
        mockDisputes.Setup(r => r.CountAsync(It.IsAny<Expression<Func<Dispute, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(3);
        _unitOfWork.Setup(u => u.Disputes).Returns(mockDisputes.Object);

        var mockPayouts = new Mock<IPayoutRepository>();
        mockPayouts.Setup(r => r.CountAsync(It.IsAny<Expression<Func<Payout, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(2);
        _unitOfWork.Setup(u => u.Payouts).Returns(mockPayouts.Object);

        var mockWallets = new Mock<IWalletRepository>();
        mockWallets.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Wallet>
            {
                new() { TotalEarnings = 5000 },
                new() { TotalEarnings = 3000 },
            });
        _unitOfWork.Setup(u => u.Wallets).Returns(mockWallets.Object);

        // Act
        var result = await _controller.GetStats(CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var stats = okResult.Value.Should().BeOfType<DashboardStatsDto>().Subject;

        stats.TotalUsers.Should().Be(10);
        stats.TotalClients.Should().Be(5);
        stats.TotalTradies.Should().Be(3);
        stats.TotalAdmins.Should().Be(1);
        stats.TotalEscrowHeld.Should().Be(3000);
        stats.PendingDisputes.Should().Be(3);
        stats.PendingWithdrawals.Should().Be(2);
        stats.PendingVerifications.Should().Be(1);
        stats.TotalRevenue.Should().Be(8000);
    }

    [Fact]
    public async Task GetRecentActivity_ReturnsActivities()
    {
        // Arrange
        _unitOfWork.Setup(u => u.Users.FindAsync(
            It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<User>
            {
                new() { FirstName = "John", LastName = "Doe", CreatedAt = DateTime.UtcNow },
            });
        _unitOfWork.Setup(u => u.Jobs.FindAsync(
            It.IsAny<Expression<Func<Job, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Job>());
        _unitOfWork.Setup(u => u.Disputes.FindAsync(
            It.IsAny<Expression<Func<Dispute, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Dispute>());
        _unitOfWork.Setup(u => u.Payouts.FindAsync(
            It.IsAny<Expression<Func<Payout, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Payout>());

        // Act
        var result = await _controller.GetRecentActivity(20, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var activities = okResult.Value.Should().BeAssignableTo<IEnumerable<RecentActivityDto>>().Subject;
        activities.Should().HaveCount(1);
        activities.First().Type.Should().Be("UserRegistered");
    }

    private static EscrowAccount CreateEscrow(decimal held) => new()
    {
        HeldAmount = held,
        TotalAmount = held,
        FundedAmount = held,
    };
}
