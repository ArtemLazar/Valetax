using AutoMapper;
using FxNet.Test.Api.DTO.Request;
using FxNet.Test.Application.Interfaces.Auth;
using FxNet.Test.Application.Models.Partner;
using Microsoft.AspNetCore.Mvc;

namespace FxNet.Test.Api.Controllers;

[ApiController]
public class PartnerController : ControllerBase
{
    private readonly IJwtService _jwtService;
    private readonly IMapper _mapper;

    public PartnerController(IJwtService jwtService, IMapper mapper)
    {
        _jwtService = jwtService;
        _mapper = mapper;
    }

    [HttpPost("/api.user.partner.rememberMe")]
    public IActionResult RememberMe([FromQuery] RememberMeRequestDto request)
    {
        var query = _mapper.Map<RememberMeRequest>(request);
        var token = _jwtService.GenerateToken(query);

        return Ok(new { token });
    }
}