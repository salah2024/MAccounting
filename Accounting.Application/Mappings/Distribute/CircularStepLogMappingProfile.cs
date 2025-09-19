using Accounting.Domain.Entities.Distribute;
using AutoMapper;

namespace Accounting.Application.Mappings.Distribute;

public class CircularStepHistoryMappingProfile : Profile
{
    public CircularStepHistoryMappingProfile()
    {
        // Insert
        this.CreateMap<clsCircularStep, clsCircularStepHistory>();
    }
}