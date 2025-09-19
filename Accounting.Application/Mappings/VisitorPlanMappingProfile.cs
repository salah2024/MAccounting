using Accounting.Application.Mappings.Common;
using Accounting.Application.Services.DistributeSection.VisitorBasePlan.Forms;
using Accounting.Domain.Entities.Distribute;
using AutoMapper;

namespace Accounting.Application.Mappings;

public class VisitorPlanMappingProfile : Profile
{
    public VisitorPlanMappingProfile()
    {
        this.CreateMap<CreateVisitorBasePlanFrm, clsVisitorBasePlan>()
            .AfterMap<TrimAllStringProperty>();

        this.CreateMap<UpdateVisitorConstantRouteFrm, clsVisitorBasePlan>()
            .AfterMap<TrimAllStringProperty>();
    }
}