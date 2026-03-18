using Fixt.Application.DTOs;
using Fixt.Application.Validators;
using FluentAssertions;
using FluentValidation.TestHelper;

namespace Fixt.Api.Tests.Milestones;

public class MilestoneValidatorTests
{
    #region SubmitMilestoneRequestValidator Tests

    private readonly SubmitMilestoneRequestValidator _submitValidator = new();

    [Fact]
    public void Submit_Valid_Request_Passes()
    {
        var request = new SubmitMilestoneRequest(
            CompletionNotes: "Work completed as specified.",
            EvidenceUrls: new List<string> { "https://storage/photo1.jpg" });

        var result = _submitValidator.TestValidate(request);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Submit_WithoutEvidenceUrls_Passes()
    {
        var request = new SubmitMilestoneRequest(
            CompletionNotes: "Work completed, no photos needed.",
            EvidenceUrls: null);

        var result = _submitValidator.TestValidate(request);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Submit_EmptyNotes_Fails()
    {
        var request = new SubmitMilestoneRequest(
            CompletionNotes: "",
            EvidenceUrls: null);

        var result = _submitValidator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.CompletionNotes)
            .WithErrorMessage("Completion notes are required when submitting a milestone.");
    }

    [Fact]
    public void Submit_NotesTooLong_Fails()
    {
        var request = new SubmitMilestoneRequest(
            CompletionNotes: new string('a', 2001),
            EvidenceUrls: null);

        var result = _submitValidator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.CompletionNotes)
            .WithErrorMessage("Completion notes cannot exceed 2000 characters.");
    }

    [Fact]
    public void Submit_TooManyEvidenceUrls_Fails()
    {
        var urls = Enumerable.Range(1, 21).Select(i => $"https://storage/photo{i}.jpg").ToList();
        var request = new SubmitMilestoneRequest(
            CompletionNotes: "Done",
            EvidenceUrls: urls);

        var result = _submitValidator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.EvidenceUrls)
            .WithErrorMessage("A maximum of 20 evidence files can be submitted.");
    }

    [Fact]
    public void Submit_EmptyEvidenceUrl_Fails()
    {
        var request = new SubmitMilestoneRequest(
            CompletionNotes: "Done",
            EvidenceUrls: new List<string> { "https://storage/photo.jpg", "" });

        var result = _submitValidator.TestValidate(request);
        result.ShouldHaveAnyValidationError();
    }

    [Fact]
    public void Submit_EvidenceUrlTooLong_Fails()
    {
        var request = new SubmitMilestoneRequest(
            CompletionNotes: "Done",
            EvidenceUrls: new List<string> { new string('a', 501) });

        var result = _submitValidator.TestValidate(request);
        result.ShouldHaveAnyValidationError();
    }

    #endregion

    #region ApproveMilestoneRequestValidator Tests

    private readonly ApproveMilestoneRequestValidator _approveValidator = new();

    [Fact]
    public void Approve_Valid_Request_Passes()
    {
        var request = new ApproveMilestoneRequest(IdempotencyKey: "approve-123-20260212");

        var result = _approveValidator.TestValidate(request);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Approve_EmptyIdempotencyKey_Fails()
    {
        var request = new ApproveMilestoneRequest(IdempotencyKey: "");

        var result = _approveValidator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.IdempotencyKey)
            .WithErrorMessage("Idempotency key is required for financial operations.");
    }

    [Fact]
    public void Approve_IdempotencyKeyTooLong_Fails()
    {
        var request = new ApproveMilestoneRequest(IdempotencyKey: new string('k', 201));

        var result = _approveValidator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.IdempotencyKey)
            .WithErrorMessage("Idempotency key cannot exceed 200 characters.");
    }

    #endregion

    #region RejectMilestoneRequestValidator Tests

    private readonly RejectMilestoneRequestValidator _rejectValidator = new();

    [Fact]
    public void Reject_Valid_Request_Passes()
    {
        var request = new RejectMilestoneRequest(Reason: "Tiling is not level, please redo.");

        var result = _rejectValidator.TestValidate(request);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Reject_EmptyReason_Fails()
    {
        var request = new RejectMilestoneRequest(Reason: "");

        var result = _rejectValidator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Reason)
            .WithErrorMessage("A reason is required when rejecting a milestone.");
    }

    [Fact]
    public void Reject_ReasonTooLong_Fails()
    {
        var request = new RejectMilestoneRequest(Reason: new string('r', 501));

        var result = _rejectValidator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Reason)
            .WithErrorMessage("Rejection reason cannot exceed 500 characters.");
    }

    #endregion
}
