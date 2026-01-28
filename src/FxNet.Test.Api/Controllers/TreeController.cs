using AutoMapper;
using FxNet.Test.Api.DTO.Request;
using FxNet.Test.Api.DTO.Response;
using FxNet.Test.Application.Interfaces.Services;
using FxNet.Test.Application.Models.Trees;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FxNet.Test.Api.Controllers;

[Authorize]
[ApiController]
public class TreeController : ControllerBase
{
    private readonly ITreeService _treeService;
    private readonly IMapper _mapper;

    public TreeController(ITreeService treeService, IMapper mapper)
    {
        _treeService = treeService;
        _mapper = mapper;
    }

    [HttpPost("/api.user.tree.get")]
    public async Task<ActionResult<MNode>> Get([FromQuery] GetTreeRequestDto request, CancellationToken ct)
    {
        var query = _mapper.Map<TreeRequest>(request);
        var tree = await _treeService.GetEntireTreeAsync(query, ct);

        var dto = _mapper.Map<MNode>(tree);

        return Ok(dto);
    }
}