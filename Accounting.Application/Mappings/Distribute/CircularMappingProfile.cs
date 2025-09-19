using Accounting.Application.Services.DistributeSection.Circular.Forms;
using Accounting.Application.Services.DistributeSection.Circular.Queries.GetCircularDataForInsertCircularStep;
using Accounting.Domain.Entities.Distribute;
using AutoMapper;

namespace Accounting.Application.Mappings.Distribute;

public class CircularMappingProfile : Profile
{
    public CircularMappingProfile()
    {
        this.CreateMap<InsertCircularFrm, clsCircular>();
        this.CreateMap<clsCircular, ResultGetCircularDataForInsertCircularStepDto>();
    }
}