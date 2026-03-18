using Fixt.Application.Common;
using Fixt.Application.DTOs;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Application.Interfaces.Services;
using Fixt.Domain.Entities;
using Fixt.Domain.Enums;
using Fixt.Persistence;

namespace Fixt.Persistence.Services;

public class ProfileService : IProfileService
{
    private readonly IClientProfileRepository _clientProfileRepository;
    private readonly ITradieProfileRepository _tradieProfileRepository;
    private readonly ISubcontractorProfileRepository _subcontractorProfileRepository;
    private readonly IUserRepository _userRepository;
    private readonly IWalletRepository _walletRepository;
    private readonly FixtDbContext _dbContext;

    public ProfileService(
        IClientProfileRepository clientProfileRepository,
        ITradieProfileRepository tradieProfileRepository,
        ISubcontractorProfileRepository subcontractorProfileRepository,
        IUserRepository userRepository,
        IWalletRepository walletRepository,
        FixtDbContext dbContext)
    {
        _clientProfileRepository = clientProfileRepository;
        _tradieProfileRepository = tradieProfileRepository;
        _subcontractorProfileRepository = subcontractorProfileRepository;
        _userRepository = userRepository;
        _walletRepository = walletRepository;
        _dbContext = dbContext;
    }

    #region Client Profile

    public async Task<Result<ClientProfileDto>> CreateClientProfileAsync(
        Guid userId,
        CreateClientProfileRequest request,
        CancellationToken cancellationToken = default)
    {
        // Check if user exists
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user == null)
            return Result.Failure<ClientProfileDto>("User not found.");

        // Check if profile already exists
        var existingProfile = await _clientProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (existingProfile != null)
            return Result.Failure<ClientProfileDto>("Client profile already exists for this user.");

        var profile = new ClientProfile
        {
            UserId = userId,
            CompanyName = request.CompanyName,
            Address = request.Address,
            City = request.City,
            Province = request.Province,
            PostalCode = request.PostalCode,
            PreferredContactMethod = request.PreferredContactMethod
        };

        await _clientProfileRepository.AddAsync(profile, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToClientProfileDto(profile, user));
    }

    public async Task<Result<ClientProfileDto>> GetClientProfileByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var profile = await _clientProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (profile == null)
            return Result.Failure<ClientProfileDto>("Client profile not found.");

        return Result.Success(MapToClientProfileDto(profile, profile.User));
    }

    public async Task<Result<ClientProfileDto>> UpdateClientProfileAsync(
        Guid userId,
        UpdateClientProfileRequest request,
        CancellationToken cancellationToken = default)
    {
        var profile = await _clientProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (profile == null)
            return Result.Failure<ClientProfileDto>("Client profile not found.");

        profile.CompanyName = request.CompanyName;
        profile.Address = request.Address;
        profile.City = request.City;
        profile.Province = request.Province;
        profile.PostalCode = request.PostalCode;
        profile.PreferredContactMethod = request.PreferredContactMethod;

        _clientProfileRepository.Update(profile);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToClientProfileDto(profile, profile.User));
    }

    #endregion

    #region Tradie Profile

    public async Task<Result<TradieProfileDto>> CreateTradieProfileAsync(
        Guid userId,
        CreateTradieProfileRequest request,
        CancellationToken cancellationToken = default)
    {
        // Check if user exists
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user == null)
            return Result.Failure<TradieProfileDto>("User not found.");

        // Check if profile already exists
        var existingProfile = await _tradieProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (existingProfile != null)
            return Result.Failure<TradieProfileDto>("Tradie profile already exists for this user.");

        var profile = new TradieProfile
        {
            UserId = userId,
            BusinessName = request.BusinessName,
            RegistrationNumber = request.RegistrationNumber,
            PrimaryTrade = request.PrimaryTrade,
            AdditionalTrades = request.AdditionalTrades,
            YearsExperience = request.YearsExperience,
            Description = request.Description,
            ServiceAreas = request.ServiceAreas,
            VerificationStatus = VerificationStatus.NotSubmitted,
            KycStatus = VerificationStatus.NotSubmitted
        };

        await _tradieProfileRepository.AddAsync(profile, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        // Auto-create wallet for the tradie
        var wallet = new Wallet
        {
            TradieProfileId = profile.Id,
            AvailableBalance = 0,
            PendingBalance = 0,
            TotalEarnings = 0,
            TotalWithdrawals = 0,
            TotalSubcontractorPayouts = 0,
            IsFrozen = false
        };
        await _walletRepository.AddAsync(wallet, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToTradieProfileDto(profile, user));
    }

    public async Task<Result<TradieProfileDto>> GetTradieProfileByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var profile = await _tradieProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (profile == null)
            return Result.Failure<TradieProfileDto>("Tradie profile not found.");

        return Result.Success(MapToTradieProfileDto(profile, profile.User));
    }

    public async Task<Result<TradieProfileDto>> GetTradieProfileByIdAsync(
        Guid profileId,
        CancellationToken cancellationToken = default)
    {
        var profile = await _tradieProfileRepository.GetByIdAsync(profileId, cancellationToken);
        if (profile == null)
            return Result.Failure<TradieProfileDto>("Tradie profile not found.");

        // Load user if not loaded
        var user = await _userRepository.GetByIdAsync(profile.UserId, cancellationToken);
        
        return Result.Success(MapToTradieProfileDto(profile, user!));
    }

    public async Task<Result<TradieProfileDto>> UpdateTradieProfileAsync(
        Guid userId,
        UpdateTradieProfileRequest request,
        CancellationToken cancellationToken = default)
    {
        var profile = await _tradieProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (profile == null)
            return Result.Failure<TradieProfileDto>("Tradie profile not found.");

        profile.BusinessName = request.BusinessName;
        profile.RegistrationNumber = request.RegistrationNumber;
        profile.PrimaryTrade = request.PrimaryTrade;
        profile.AdditionalTrades = request.AdditionalTrades;
        profile.YearsExperience = request.YearsExperience;
        profile.Description = request.Description;
        profile.ServiceAreas = request.ServiceAreas;

        _tradieProfileRepository.Update(profile);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToTradieProfileDto(profile, profile.User));
    }

    public async Task<Result<PagedResult<TradieProfileSummaryDto>>> SearchTradieProfilesAsync(
        string? trade,
        string? location,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        // Only show verified tradies in public search
        var result = await _tradieProfileRepository.SearchAsync(
            trade, 
            location, 
            VerificationStatus.Verified, 
            page, 
            pageSize, 
            cancellationToken);

        var dtos = result.Items
            .Select(MapToTradieProfileSummaryDto)
            .ToList();

        return Result.Success(new PagedResult<TradieProfileSummaryDto>(
            dtos, 
            result.TotalCount, 
            result.Page, 
            result.PageSize));
    }

    #endregion

    #region Subcontractor Profile

    public async Task<Result<SubcontractorProfileDto>> CreateSubcontractorProfileAsync(
        Guid userId,
        CreateSubcontractorProfileRequest request,
        CancellationToken cancellationToken = default)
    {
        // Check if user exists
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user == null)
            return Result.Failure<SubcontractorProfileDto>("User not found.");

        // Check if profile already exists
        var existingProfile = await _subcontractorProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (existingProfile != null)
            return Result.Failure<SubcontractorProfileDto>("Subcontractor profile already exists for this user.");

        var profile = new SubcontractorProfile
        {
            UserId = userId,
            PrimarySkill = request.PrimarySkill,
            AdditionalSkills = request.AdditionalSkills,
            IdNumber = request.IdNumber,
            PreferredPaymentMethod = request.PreferredPaymentMethod,
            BankName = request.BankName,
            BankAccountNumber = request.BankAccountNumber,
            BankBranchCode = request.BankBranchCode,
            BankAccountType = request.BankAccountType,
            EWalletNumber = request.EWalletNumber,
            KycStatus = VerificationStatus.NotSubmitted
        };

        await _subcontractorProfileRepository.AddAsync(profile, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToSubcontractorProfileDto(profile, user, null));
    }

    public async Task<Result<SubcontractorProfileDto>> GetSubcontractorProfileByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var profile = await _subcontractorProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (profile == null)
            return Result.Failure<SubcontractorProfileDto>("Subcontractor profile not found.");

        return Result.Success(MapToSubcontractorProfileDto(profile, profile.User, profile.InvitedByTradie));
    }

    public async Task<Result<SubcontractorProfileDto>> UpdateSubcontractorProfileAsync(
        Guid userId,
        UpdateSubcontractorProfileRequest request,
        CancellationToken cancellationToken = default)
    {
        var profile = await _subcontractorProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (profile == null)
            return Result.Failure<SubcontractorProfileDto>("Subcontractor profile not found.");

        profile.PrimarySkill = request.PrimarySkill;
        profile.AdditionalSkills = request.AdditionalSkills;
        profile.PreferredPaymentMethod = request.PreferredPaymentMethod;
        profile.BankName = request.BankName;
        profile.BankAccountNumber = request.BankAccountNumber;
        profile.BankBranchCode = request.BankBranchCode;
        profile.BankAccountType = request.BankAccountType;
        profile.EWalletNumber = request.EWalletNumber;

        _subcontractorProfileRepository.Update(profile);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToSubcontractorProfileDto(profile, profile.User, profile.InvitedByTradie));
    }

    #endregion

    #region Mapping Helpers

    private static ClientProfileDto MapToClientProfileDto(ClientProfile profile, User user) => new(
        profile.Id,
        profile.UserId,
        user.FullName,
        profile.CompanyName,
        profile.Address,
        profile.City,
        profile.Province,
        profile.PostalCode,
        profile.PreferredContactMethod,
        profile.CreatedAt);

    private static TradieProfileDto MapToTradieProfileDto(TradieProfile profile, User user) => new(
        profile.Id,
        profile.UserId,
        user.FullName,
        profile.BusinessName,
        profile.RegistrationNumber,
        profile.PrimaryTrade,
        profile.AdditionalTrades,
        profile.YearsExperience,
        profile.Description,
        profile.ServiceAreas,
        profile.VerificationStatus,
        profile.KycStatus,
        profile.AverageRating,
        profile.TotalReviews,
        profile.CompletedJobs,
        profile.CreatedAt);

    private static TradieProfileSummaryDto MapToTradieProfileSummaryDto(TradieProfile profile) => new(
        profile.Id,
        profile.BusinessName,
        profile.PrimaryTrade,
        profile.AverageRating,
        profile.TotalReviews,
        profile.CompletedJobs,
        profile.VerificationStatus == VerificationStatus.Verified);

    private static SubcontractorProfileDto MapToSubcontractorProfileDto(
        SubcontractorProfile profile, 
        User user, 
        TradieProfile? invitedByTradie) => new(
        profile.Id,
        profile.UserId,
        user.FullName,
        profile.InvitedByTradieId,
        invitedByTradie?.BusinessName,
        profile.PrimarySkill,
        profile.AdditionalSkills,
        profile.KycStatus,
        profile.PreferredPaymentMethod,
        profile.CreatedAt);

    #endregion
}
