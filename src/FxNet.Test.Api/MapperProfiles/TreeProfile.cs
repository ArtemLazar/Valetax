using AutoMapper;
using FxNet.Test.Api.DTO.Request;
using FxNet.Test.Api.DTO.Response;
using FxNet.Test.Application.Models.Node;
using FxNet.Test.Application.Models.Trees;
using FxNet.Test.Domain.Entities;

namespace FxNet.Test.Api.MapperProfiles;

public class TreeProfile : Profile
{
    public TreeProfile()
    {
        CreateMap<GetTreeRequestDto, TreeRequest>();
        CreateMap<DeleteNodeRequestDto, DeleteNodeRequest>();
        CreateMap<Node, NodeItem>()
            .ForMember(dest => dest.TreeName, opt => opt.MapFrom(src => src.Tree.Name))
            .ForMember(dest => dest.Children, opt => opt.MapFrom(src => src.Children))
            .ReverseMap();
        CreateMap<NodeItem, MNode>().ReverseMap();
        CreateMap<NodeItem, MNodeItem>();
        CreateMap<TreeItem, MNode>()
            .ForMember(dest => dest.TreeId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.TreeName, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Children, opt => opt.MapFrom(src => src.Nodes));
        CreateMap<CreateNodeRequestDto, CreateNodeRequest>();
        CreateMap<RenameNodeRequestDto, RenameNodeRequest>();
        CreateMap<Tree, TreeItem>()
            .ForMember(dest => dest.Nodes, opt => opt.MapFrom(src => src.Nodes))
            .ReverseMap();
    }
}