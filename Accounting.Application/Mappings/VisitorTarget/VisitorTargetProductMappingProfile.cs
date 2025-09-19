using Accounting.Application.Services.VisitorTargetSection.VisitorTarget.Forms;
using Accounting.Domain.Entities.Target;
using AutoMapper;

namespace Accounting.Application.Mappings.VisitorTarget;

public class VisitorTargetProductMappingProfile : Profile
{
    public VisitorTargetProductMappingProfile()
    {
        this.CreateMap<VisitorTargetProductDto, clsVisitorTargetProduct>();
        this.CreateMap<VisitorTargetProductDto, clsVisitorTargetProduct>();
    }
}