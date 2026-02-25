using AutoMapper;
using backend.DTOs;
using Shared.Models;

namespace backend.Mappers;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<TaskItem, TaskDto>()
            .ForMember(dest => dest.Tags,
                opt => opt.MapFrom(src => src.TaskTags
                    .Select(tt => new TagDto(tt.Tag.Id, tt.Tag.Name))
                    .ToList()));
    }
}
