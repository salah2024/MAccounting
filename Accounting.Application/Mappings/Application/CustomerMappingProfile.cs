using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Domain.Entities.Identity;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Accounting.Application.Services.Application.Customer.Queries.GetAllCustomersWithVisitorId;

namespace Accounting.Application.Mappings.Application
{
    public class CustomerMappingProfile : Profile
    {
        public CustomerMappingProfile()
        {
            this.CreateMap<clsUserInfo, ResultGetAllCustomersWithVisitorIdDto>();
        }
    }
}
