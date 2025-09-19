using Accounting.Application.Services.SalarySection.Personnel.Forms;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.UserManager;
using AutoMapper;

namespace Accounting.Application.Mappings.Salary;

public class PersonnelMappingProfile : Profile
{
    public PersonnelMappingProfile()
    {
        this.CreateMap<InsertPersonnelFrm, clsUserInfo>().ReverseMap();
        this.CreateMap<InsertPersonnelFrm, clsUserMoreInfo>().ReverseMap();
    }
}