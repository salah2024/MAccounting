using Accounting.Application.Services.DistributeSection.CircularStep.Forms;
using Accounting.Domain.Entities.Distribute;
using AutoMapper;

namespace Accounting.Application.Mappings.Distribute;

public class CircularStepMappingProfile : Profile
{
    public CircularStepMappingProfile()
    {
        // Insert
        this.CreateMap<MainInsertCircularStepDto, clsCircularStep>();
        this.CreateMap<InsertCircularStepWithNumbersAndPrizesFrm, MainInsertCircularStepDto>();
        this.CreateMap<InsertCircularStepWithNumbersAndDiscountFrm, MainInsertCircularStepDto>();
        this.CreateMap<InsertCircularStepWithNumbersAndPaymentDeadLineDaysCountFrm, MainInsertCircularStepDto>();
        this.CreateMap<InsertCircularStepWithPriceAndPrizes, MainInsertCircularStepDto>();

        // Update
        this.CreateMap<MainUpdateCircularStepDto, clsCircularStep>()
            .ForMember(x => x.Prizes,
                opt => opt.Ignore());
        this.CreateMap<UpdateCircularStepWithNumbersAndPrizesFrm, MainUpdateCircularStepDto>();
    }
}