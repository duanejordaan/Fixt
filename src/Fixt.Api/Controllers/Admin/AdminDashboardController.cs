using Fixt.Application.DTOs.Admin;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fixt.Api.Controllers.Admin;

[Authorize(Policy = "RequireAdminRole")]
[Route("api/admin/dashboard")]
public class AdminDashboardController : ApiController
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ILogger<AdminDashboardController> _logger;

    public AdminDashboardController(
        IUnitOfWork unitOfWork,
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ILogger<AdminDashboardController> logger)
    {
        _unitOfWork = unitOfWork;
        _userManager = userManager;
        _roleManager = roleManager;
        _logger = logger;
    }

    [HttpGet("stats")]
    [ProducesResponseType(typeof(DashboardStatsDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStats(CancellationToken cancellationToken)
    {
        var totalUsers = await _unitOfWork.Users.CountAsync(cancellationToken: cancellationToken);
        var totalClients = await _unitOfWork.ClientProfiles.CountAsync(cancellationToken: cancellationToken);
        var totalTradies = await _unitOfWork.TradieProfiles.CountAsync(cancellationToken: cancellationToken);
        var totalSubcontractors = await _unitOfWork.SubcontractorProfiles.CountAsync(cancellationToken: cancellationToken);

        // Count admins via Identity
        var adminRole = await _roleManager.FindByNameAsync("Admin");
        var totalAdmins = adminRole != null
            ? (await _userManager.GetUsersInRoleAsync("Admin")).Count
            : 0;

        var totalJobs = await _unitOfWork.Jobs.CountAsync(cancellationToken: cancellationToken);
        var activeJobs = await _unitOfWork.Jobs.CountAsync(
            j => j.Status == JobStatus.Open || j.Status == JobStatus.Accepted ||
                 j.Status == JobStatus.InProgress,
            cancellationToken);
        var completedJobs = await _unitOfWork.Jobs.CountAsync(
            j => j.Status == JobStatus.Completed, cancellationToken);

        var escrowAccounts = await _unitOfWork.EscrowAccounts.GetAllAsync(cancellationToken);
        var totalEscrowHeld = escrowAccounts.Sum(e => e.HeldAmount);

        var pendingDisputes = await _unitOfWork.Disputes.CountAsync(
            d => d.Status == DisputeStatus.Open || d.Status == DisputeStatus.UnderReview,
            cancellationToken);

        var pendingWithdrawals = await _unitOfWork.Payouts.CountAsync(
            p => p.Status == WithdrawalStatus.Pending || p.Status == WithdrawalStatus.AwaitingApproval,
            cancellationToken);

        var pendingVerifications = await _unitOfWork.TradieProfiles.CountAsync(
            t => t.VerificationStatus == VerificationStatus.Pending,
            cancellationToken);

        var wallets = await _unitOfWork.Wallets.GetAllAsync(cancellationToken);
        var totalRevenue = wallets.Sum(w => w.TotalEarnings);

        var stats = new DashboardStatsDto(
            TotalUsers: totalUsers,
            TotalClients: totalClients,
            TotalTradies: totalTradies,
            TotalSubcontractors: totalSubcontractors,
            TotalAdmins: totalAdmins,
            ActiveJobs: activeJobs,
            CompletedJobs: completedJobs,
            TotalJobs: totalJobs,
            TotalEscrowHeld: totalEscrowHeld,
            PendingDisputes: pendingDisputes,
            PendingWithdrawals: pendingWithdrawals,
            PendingVerifications: pendingVerifications,
            TotalRevenue: totalRevenue,
            GeneratedAt: DateTime.UtcNow);

        return Ok(stats);
    }

    [HttpGet("activity")]
    [ProducesResponseType(typeof(IReadOnlyList<RecentActivityDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRecentActivity(
        [FromQuery] int count = 20,
        CancellationToken cancellationToken = default)
    {
        var activities = new List<RecentActivityDto>();

        // Recent users
        var recentUsers = await _unitOfWork.Users.FindAsync(
            u => true, cancellationToken);
        foreach (var user in recentUsers.OrderByDescending(u => u.CreatedAt).Take(count / 4))
        {
            activities.Add(new RecentActivityDto(
                Type: "UserRegistered",
                Description: $"{user.FullName} registered",
                ReferenceId: user.Id.ToString(),
                OccurredAt: user.CreatedAt));
        }

        // Recent jobs
        var recentJobs = await _unitOfWork.Jobs.FindAsync(
            j => true, cancellationToken);
        foreach (var job in recentJobs.OrderByDescending(j => j.CreatedAt).Take(count / 4))
        {
            activities.Add(new RecentActivityDto(
                Type: "JobCreated",
                Description: $"Job \"{job.Title}\" created",
                ReferenceId: job.Id.ToString(),
                OccurredAt: job.CreatedAt));
        }

        // Recent disputes
        var recentDisputes = await _unitOfWork.Disputes.FindAsync(
            d => true, cancellationToken);
        foreach (var dispute in recentDisputes.OrderByDescending(d => d.CreatedAt).Take(count / 4))
        {
            activities.Add(new RecentActivityDto(
                Type: "DisputeOpened",
                Description: $"Dispute opened: {dispute.Category}",
                ReferenceId: dispute.Id.ToString(),
                OccurredAt: dispute.CreatedAt));
        }

        // Recent payouts
        var recentPayouts = await _unitOfWork.Payouts.FindAsync(
            p => true, cancellationToken);
        foreach (var payout in recentPayouts.OrderByDescending(p => p.CreatedAt).Take(count / 4))
        {
            activities.Add(new RecentActivityDto(
                Type: "WithdrawalRequested",
                Description: $"Withdrawal of R{payout.Amount:N2} requested",
                ReferenceId: payout.Id.ToString(),
                OccurredAt: payout.CreatedAt));
        }

        var sorted = activities.OrderByDescending(a => a.OccurredAt).Take(count).ToList();
        return Ok(sorted);
    }
}
