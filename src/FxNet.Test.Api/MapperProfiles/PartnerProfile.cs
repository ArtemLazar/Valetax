using AutoMapper;
using FxNet.Test.Api.DTO.Request;
using FxNet.Test.Application.Models.Partner;

namespace FxNet.Test.Api.MapperProfiles;

public class PartnerProfile : Profile
{
    public PartnerProfile()
    {
        CreateMap<RememberMeRequestDto, RememberMeRequest>();
    }
}