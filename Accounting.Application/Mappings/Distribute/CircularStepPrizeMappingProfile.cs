using Accounting.Application.Services.DistributeSection.CircularStep.Forms;
using Accounting.Domain.Entities.Distribute;
using AutoMapper;

namespace Accounting.Application.Mappings.Distribute;

public class CircularStepPrizeMappingProfile : Profile
{
    public CircularStepPrizeMappingProfile()
    {
        this.CreateMap<CircularStepPrizeForAddDto, clsCircularStepPrize>();
        this.CreateMap<CircularStepPrizeForUpdateDto, clsCircularStepPrize>();
    }
}