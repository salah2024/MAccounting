using Accounting.Application.Services.VisitorTargetSection.VisitorTarget.Forms;
using Accounting.Domain.Entities.Target;
using AutoMapper;

namespace Accounting.Application.Mappings.VisitorTarget;

public class VisitorTargetMappingProfile : Profile
{
    public VisitorTargetMappingProfile()
    {
        this.CreateMap<CreateVisitorTargetFrm, clsVisitorTarget>();
        this.CreateMap<UpdateVisitorTargetFrm, clsVisitorTarget>();
    }   
}