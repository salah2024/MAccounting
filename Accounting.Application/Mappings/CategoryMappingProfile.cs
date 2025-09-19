using Accounting.Application.Services.BankAndChequeSection.Bank.Queries.GetAllBank;
using Accounting.Application.Services.Store.User.RegisterUser.Commands;
using Accounting.Domain.Entities.BankAndCheque;
using Accounting.Domain.Entities.Identity;
using AutoMapper;

namespace Accounting.Application.Mappings;

public class CategoryMappingProfile : Profile
{
    public CategoryMappingProfile()
    {
        this.CreateMap<clsBank, ResultGetAllBankDto>();
        this.CreateMap<RequestRegisterUserDto, clsUserInfo>();
        //this.CreateMap<RequestRegisterUserDto, clsUserInfo>();
    }
}