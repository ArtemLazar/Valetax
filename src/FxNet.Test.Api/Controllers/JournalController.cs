using AutoMapper;
using FxNet.Test.Api.DTO.Request;
using FxNet.Test.Api.DTO.Response;
using FxNet.Test.Application.Interfaces.Services;
using FxNet.Test.Application.Models;
using FxNet.Test.Application.Models.Journals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FxNet.Test.Api.Controllers;

[Authorize]
[ApiController]
public class JournalController : ControllerBase
{
    private readonly IJournalService _journalService;
    private readonly IMapper _mapper;

    public JournalController(IJournalService journalService, IMapper mapper)
    {
        _journalService = journalService;
        _mapper = mapper;
    }

    [HttpPost("/api.user.journal.getRange")]
    public async Task<ActionResult<RangeResult<MJournalInfo>>> GetRange(
        [FromQuery] GetRangeRequestDto requestQuery,
        [FromBody] JournalFilterRequestDto? filterDto,
        CancellationToken ct)
    {
        var query = _mapper.Map<JournalQuery>(requestQuery);
        var filter = filterDto == null ? null : _mapper.Map<JournalFilter>(filterDto);
        var result = await _journalService.GetRangeAsync(query, filter, ct);

        var mapped = new RangeResult<MJournalInfo>
        {
            Skip = result.Skip,
            Count = result.Count,
            Items = _mapper.Map<List<MJournalInfo>>(result.Items)
        };

        return Ok(mapped);
    }

    [HttpPost("/api.user.journal.getSingle")]
    public async Task<ActionResult<MJournal>> GetSingle([FromQuery] GetSingleJournalRequestDto request,
        CancellationToken ct)
    {
        var query = _mapper.Map<SingleJournal>(request);
        var item = await _journalService.GetSingleAsync(query, ct);

        if (item == null)
        {
            return NotFound();
        }

        var dto = _mapper.Map<MJournal>(item);

        return Ok(dto);
    }
}