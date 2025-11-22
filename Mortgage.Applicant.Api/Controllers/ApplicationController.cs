using Microsoft.AspNetCore.Mvc;
using Mortgage.Applicant.Core.Models;
using Mortgage.Applicant.Core.Models.Abstractions;

namespace Mortgage.Applicant.Api.Controllers;

[ApiController]
[Route("api/application")]
public class ApplicationController : ControllerBase
{
    private readonly IDraftService _draftService;
    private readonly IRateService _rateService;
    private readonly ISubmitService _submitService;
    private readonly IUserDataService _userDataService;

    public ApplicationController(
        IDraftService draftService,
        IRateService rateService,
        ISubmitService submitService,
        IUserDataService userDataService)
    {
        _draftService = draftService;
        _rateService = rateService;
        _submitService = submitService;
        _userDataService = userDataService;
    }

    [HttpGet("{applicationId}/draft")]
    public async Task<ActionResult<ApplicationDraft>> GetDraft(string applicationId)
    {
        var draft = await _draftService.GetDraftAsync(applicationId);
        if (draft == null)
            return NotFound();
        return Ok(draft);
    }

    [HttpPut("{applicationId}/draft")]
    public async Task<IActionResult> SaveDraft(string applicationId, [FromBody] ApplicationDraft draft)
    {
        draft.ApplicationId = applicationId;
        await _draftService.SaveDraftAsync(draft);
        return NoContent();
    }

    [HttpPost("rate-quote")]
    public async Task<ActionResult<decimal>> GetRateQuote([FromBody] RateQuoteRequest request)
    {
        var rate = await _rateService.GetMonthlyRateAsync(request);
        return Ok(rate);
    }

    [HttpPost("{applicationId}/submit")]
    public async Task<ActionResult<ApplicationSubmission>> Submit(string applicationId)
    {
        var submission = await _submitService.SubmitAsync(applicationId);
        return Ok(submission);
    }

    [HttpGet("profile/{applicantId}")]
    public async Task<ActionResult<ApplicantProfile>> GetProfile(string applicantId)
    {
        var profile = await _userDataService.GetProfileAsync(applicantId);
        if (profile == null)
            return NotFound();
        return Ok(profile);
    }
}
