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

public class AdminTradiesControllerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<ICurrentUserService> _currentUserService;
    private readonly AdminTradiesController _controller;
    private readonly Guid _adminId = Guid.NewGuid();

    public AdminTradiesControllerTests()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
        _currentUserService = new Mock<ICurrentUserService>();
        _currentUserService.Setup(s => s.UserId).Returns(_adminId);
        var logger = new Mock<ILogger<AdminTradiesController>>();

        _controller = new AdminTradiesController(
            _unitOfWork.Object,
            _currentUserService.Object,
            logger.Object);
    }

    [Fact]
    public async Task VerifyTradie_SetsVerifiedFields()
    {
        // Arrange
        var tradieId = Guid.NewGuid();
        var tradie = new TradieProfile
        {
            Id = tradieId,
            VerificationStatus = VerificationStatus.Pending,
            BusinessName = "Test Plumbing",
            PrimaryTrade = "Plumbing",
            UserId = Guid.NewGuid(),
        };
        _unitOfWork.Setup(u => u.TradieProfiles.GetByIdAsync(tradieId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tradie);
        _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _controller.VerifyTradie(
            tradieId,
            new VerifyTradieRequest(null),
            CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        tradie.VerificationStatus.Should().Be(VerificationStatus.Verified);
        tradie.VerifiedAt.Should().NotBeNull();
        tradie.VerifiedBy.Should().Be(_adminId);
    }

    [Fact]
    public async Task RejectTradie_SetsRejectedStatus()
    {
        // Arrange
        var tradieId = Guid.NewGuid();
        var tradie = new TradieProfile
        {
            Id = tradieId,
            VerificationStatus = VerificationStatus.Pending,
            BusinessName = "Bad Business",
            PrimaryTrade = "Electrical",
            UserId = Guid.NewGuid(),
        };
        _unitOfWork.Setup(u => u.TradieProfiles.GetByIdAsync(tradieId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tradie);
        _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _controller.RejectTradie(
            tradieId,
            new RejectTradieRequest("Invalid license"),
            CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        tradie.VerificationStatus.Should().Be(VerificationStatus.Rejected);
    }

    [Fact]
    public async Task VerifyTradie_NotFound_Returns404()
    {
        // Arrange
        _unitOfWork.Setup(u => u.TradieProfiles.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((TradieProfile?)null);

        // Act
        var result = await _controller.VerifyTradie(
            Guid.NewGuid(),
            new VerifyTradieRequest(null),
            CancellationToken.None);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task GetTradies_ReturnsPagedList()
    {
        // Arrange
        var tradies = new List<TradieProfile>
        {
            new()
            {
                Id = Guid.NewGuid(), UserId = Guid.NewGuid(),
                BusinessName = "Alpha Plumbing", PrimaryTrade = "Plumbing",
                VerificationStatus = VerificationStatus.Pending, CreatedAt = DateTime.UtcNow,
            },
        };
        _unitOfWork.Setup(u => u.TradieProfiles.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(tradies);
        _unitOfWork.Setup(u => u.Users.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { FirstName = "Alpha", LastName = "Owner" });

        // Act
        var result = await _controller.GetTradies(
            verificationStatus: "Pending",
            page: 1,
            pageSize: 20,
            cancellationToken: CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var paged = okResult.Value.Should().BeOfType<AdminPagedResult<AdminTradieListDto>>().Subject;
        paged.TotalCount.Should().Be(1);
        paged.Items.First().BusinessName.Should().Be("Alpha Plumbing");
    }
}
