using AutoMapper;
using FxNet.Test.Api.DTO.Request;
using FxNet.Test.Api.DTO.Response;
using FxNet.Test.Application.Models.Journals;
using FxNet.Test.Domain.Entities;

namespace FxNet.Test.Api.MapperProfiles;

public class JournalProfile : Profile
{
    public JournalProfile()
    {
        CreateMap<JournalItem, MJournalInfo>();
        CreateMap<JournalItem, MJournal>();
        CreateMap<GetRangeRequestDto, JournalQuery>();
        CreateMap<JournalFilterRequestDto, JournalFilter>();
        CreateMap<JournalEvent, JournalItem>();
        CreateMap<GetSingleJournalRequestDto, SingleJournal>()
            .ForMember(dest => dest.EventId, opt => opt.MapFrom(src => src.Id));
    }
}