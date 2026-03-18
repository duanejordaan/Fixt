using Fixt.Application.DTOs.Admin;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Fixt.Api.Controllers.Admin;

[Authorize(Policy = "RequireAdminRole")]
[Route("api/admin/users")]
public class AdminUsersController : ApiController
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<AdminUsersController> _logger;

    public AdminUsersController(
        IUnitOfWork unitOfWork,
        UserManager<IdentityUser> userManager,
        ICurrentUserService currentUserService,
        ILogger<AdminUsersController> logger)
    {
        _unitOfWork = unitOfWork;
        _userManager = userManager;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(AdminPagedResult<AdminUserListDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUsers(
        [FromQuery] string? search = null,
        [FromQuery] string? role = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var allUsers = await _unitOfWork.Users.GetAllAsync(cancellationToken);
        var query = allUsers.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.ToLowerInvariant();
            query = query.Where(u =>
                u.Email.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                u.FirstName.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                u.LastName.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                u.FullName.Contains(s, StringComparison.OrdinalIgnoreCase));
        }

        if (isActive.HasValue)
            query = query.Where(u => u.IsActive == isActive.Value);

        var users = query.OrderByDescending(u => u.CreatedAt).ToList();

        // Filter by role if specified (requires Identity lookup)
        var userDtos = new List<AdminUserListDto>();
        foreach (var user in users)
        {
            var identityUser = await _userManager.FindByEmailAsync(user.Email);
            var roles = identityUser != null
                ? await _userManager.GetRolesAsync(identityUser)
                : new List<string>();
            var userRole = roles.FirstOrDefault() ?? "Unknown";

            if (!string.IsNullOrWhiteSpace(role) &&
                !userRole.Equals(role, StringComparison.OrdinalIgnoreCase))
                continue;

            // Check wallet frozen status
            var walletFrozen = false;
            if (user.TradieProfile?.Wallet != null)
                walletFrozen = user.TradieProfile.Wallet.IsFrozen;
            else
            {
                var tradieProfile = await _unitOfWork.TradieProfiles
                    .FirstOrDefaultAsync(t => t.UserId == user.Id, cancellationToken);
                if (tradieProfile != null)
                {
                    var wallet = await _unitOfWork.Wallets
                        .FirstOrDefaultAsync(w => w.TradieProfileId == tradieProfile.Id, cancellationToken);
                    walletFrozen = wallet?.IsFrozen ?? false;
                }
            }

            userDtos.Add(new AdminUserListDto(
                Id: user.Id,
                Email: user.Email,
                FirstName: user.FirstName,
                LastName: user.LastName,
                PhoneNumber: user.PhoneNumber,
                Role: userRole,
                IsActive: user.IsActive,
                EmailConfirmed: user.EmailConfirmed,
                WalletFrozen: walletFrozen,
                CreatedAt: user.CreatedAt,
                LastLoginAt: user.LastLoginAt));
        }

        var totalCount = userDtos.Count;
        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
        var pagedItems = userDtos.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return Ok(new AdminPagedResult<AdminUserListDto>(
            Items: pagedItems,
            TotalCount: totalCount,
            Page: page,
            PageSize: pageSize,
            TotalPages: totalPages,
            HasNextPage: page < totalPages,
            HasPreviousPage: page > 1));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AdminUserDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetUser(Guid id, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.GetWithProfilesAsync(id, cancellationToken);
        if (user == null)
            return NotFound(new { message = "User not found" });

        var identityUser = await _userManager.FindByEmailAsync(user.Email);
        var roles = identityUser != null
            ? await _userManager.GetRolesAsync(identityUser)
            : new List<string>();

        AdminClientProfileDto? clientProfile = null;
        if (user.ClientProfile != null)
        {
            clientProfile = new AdminClientProfileDto(
                Id: user.ClientProfile.Id,
                CompanyName: user.ClientProfile.CompanyName,
                City: user.ClientProfile.City,
                Province: user.ClientProfile.Province,
                VerificationStatus: Domain.Enums.VerificationStatus.NotSubmitted);
        }

        AdminTradieProfileDto? tradieProfile = null;
        if (user.TradieProfile != null)
        {
            tradieProfile = new AdminTradieProfileDto(
                Id: user.TradieProfile.Id,
                BusinessName: user.TradieProfile.BusinessName,
                PrimaryTrade: user.TradieProfile.PrimaryTrade,
                YearsExperience: user.TradieProfile.YearsExperience,
                VerificationStatus: user.TradieProfile.VerificationStatus,
                KycStatus: user.TradieProfile.KycStatus,
                AverageRating: user.TradieProfile.AverageRating,
                TotalReviews: user.TradieProfile.TotalReviews,
                CompletedJobs: user.TradieProfile.CompletedJobs,
                VerifiedAt: user.TradieProfile.VerifiedAt);
        }

        AdminWalletSummaryDto? walletDto = null;
        if (user.TradieProfile != null)
        {
            var wallet = await _unitOfWork.Wallets
                .FirstOrDefaultAsync(w => w.TradieProfileId == user.TradieProfile.Id, cancellationToken);
            if (wallet != null)
            {
                walletDto = new AdminWalletSummaryDto(
                    Id: wallet.Id,
                    AvailableBalance: wallet.AvailableBalance,
                    PendingBalance: wallet.PendingBalance,
                    TotalEarnings: wallet.TotalEarnings,
                    TotalWithdrawals: wallet.TotalWithdrawals,
                    IsFrozen: wallet.IsFrozen,
                    FreezeReason: wallet.FreezeReason,
                    FrozenAt: wallet.FrozenAt);
            }
        }

        var totalJobs = user.ClientProfile != null
            ? await _unitOfWork.Jobs.CountAsync(j => j.ClientProfileId == user.ClientProfile.Id, cancellationToken)
            : 0;
        var totalReviews = user.TradieProfile != null
            ? await _unitOfWork.Reviews.CountAsync(r => r.TradieProfileId == user.TradieProfile.Id, cancellationToken)
            : 0;
        var totalDisputes = await _unitOfWork.Disputes.CountAsync(
            d => d.RaisedByUserId == user.Id, cancellationToken);

        var detail = new AdminUserDetailDto(
            Id: user.Id,
            Email: user.Email,
            FirstName: user.FirstName,
            LastName: user.LastName,
            PhoneNumber: user.PhoneNumber,
            Role: roles.FirstOrDefault() ?? "Unknown",
            IsActive: user.IsActive,
            EmailConfirmed: user.EmailConfirmed,
            CreatedAt: user.CreatedAt,
            LastLoginAt: user.LastLoginAt,
            ClientProfile: clientProfile,
            TradieProfile: tradieProfile,
            Wallet: walletDto,
            TotalJobs: totalJobs,
            TotalReviews: totalReviews,
            TotalDisputes: totalDisputes);

        return Ok(detail);
    }

    [HttpPost("{id:guid}/freeze")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> FreezeAccount(
        Guid id,
        [FromBody] FreezeAccountRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.GetWithProfilesAsync(id, cancellationToken);
        if (user == null)
            return NotFound(new { message = "User not found" });

        user.IsActive = false;
        _unitOfWork.Users.Update(user);

        // Freeze wallet if tradie
        if (user.TradieProfile != null)
        {
            var wallet = await _unitOfWork.Wallets
                .FirstOrDefaultAsync(w => w.TradieProfileId == user.TradieProfile.Id, cancellationToken);
            if (wallet != null)
            {
                wallet.IsFrozen = true;
                wallet.FreezeReason = request.Reason;
                wallet.FrozenAt = DateTime.UtcNow;
                wallet.FrozenBy = _currentUserService.UserId;
                _unitOfWork.Wallets.Update(wallet);
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogWarning("Admin {AdminId} froze account {UserId}: {Reason}",
            _currentUserService.UserId, id, request.Reason);

        return Ok(new { message = "Account frozen successfully" });
    }

    [HttpPost("{id:guid}/unfreeze")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UnfreezeAccount(Guid id, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.GetWithProfilesAsync(id, cancellationToken);
        if (user == null)
            return NotFound(new { message = "User not found" });

        user.IsActive = true;
        _unitOfWork.Users.Update(user);

        if (user.TradieProfile != null)
        {
            var wallet = await _unitOfWork.Wallets
                .FirstOrDefaultAsync(w => w.TradieProfileId == user.TradieProfile.Id, cancellationToken);
            if (wallet != null)
            {
                wallet.IsFrozen = false;
                wallet.FreezeReason = null;
                wallet.FrozenAt = null;
                wallet.FrozenBy = null;
                _unitOfWork.Wallets.Update(wallet);
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Admin {AdminId} unfroze account {UserId}",
            _currentUserService.UserId, id);

        return Ok(new { message = "Account unfrozen successfully" });
    }

    [HttpPut("{id:guid}/role")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangeRole(
        Guid id,
        [FromBody] ChangeRoleRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id, cancellationToken);
        if (user == null)
            return NotFound(new { message = "User not found" });

        var identityUser = await _userManager.FindByEmailAsync(user.Email);
        if (identityUser == null)
            return NotFound(new { message = "Identity user not found" });

        var validRoles = new[] { "Client", "Tradie", "Subcontractor", "Admin" };
        if (!validRoles.Contains(request.NewRole))
            return BadRequest(new { message = "Invalid role" });

        var currentRoles = await _userManager.GetRolesAsync(identityUser);
        await _userManager.RemoveFromRolesAsync(identityUser, currentRoles);
        await _userManager.AddToRoleAsync(identityUser, request.NewRole);

        _logger.LogWarning("Admin {AdminId} changed role of user {UserId} from {OldRole} to {NewRole}",
            _currentUserService.UserId, id, currentRoles.FirstOrDefault(), request.NewRole);

        return Ok(new { message = $"Role changed to {request.NewRole}" });
    }
}
