using AutoMapper;
using FxNet.Test.Api.DTO.Request;
using FxNet.Test.Api.DTO.Response;
using FxNet.Test.Application.Interfaces.Services;
using FxNet.Test.Application.Models.Node;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FxNet.Test.Api.Controllers;

[Authorize]
[ApiController]
public class TreeNodeController : ControllerBase
{
    private readonly INodeService _nodeService;
    private readonly IMapper _mapper;

    public TreeNodeController(IMapper mapper, INodeService nodeService)
    {
        _mapper = mapper;
        _nodeService = nodeService;
    }

    [HttpPost("/api.user.tree.node.create")]
    public async Task<ActionResult> Create([FromQuery] CreateNodeRequestDto requestDto, CancellationToken ct)
    {
        var request = _mapper.Map<CreateNodeRequest>(requestDto);

        await _nodeService.CreateNodeAsync(request, ct);

        return Ok();
    }

    [HttpPost("/api.user.tree.node.delete")]
    public async Task<IActionResult> Delete([FromQuery] DeleteNodeRequestDto requestDto, CancellationToken ct)
    {
        var request = _mapper.Map<DeleteNodeRequest>(requestDto);

        await _nodeService.DeleteNodeAsync(request, ct);

        return Ok();
    }

    [HttpPost("/api.user.tree.node.rename")]
    public async Task<ActionResult> Rename([FromQuery] RenameNodeRequestDto requestDto, CancellationToken ct)
    {
        var request = _mapper.Map<RenameNodeRequest>(requestDto);

        await _nodeService.RenameNodeAsync(request, ct);

        return Ok();
    }
}