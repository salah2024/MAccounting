using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetAllUserGroupForCustomer;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllUserGroupForCustomer;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllUserGroupForCustomerIraqIraq;

public class GetAllUserGroupForCustomerIraqService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllUserGroupForCustomerIraqService
{
    private IDataBaseContext _context = context;
    private readonly Guid languageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();

    public ResultDto<List<ResultGetAllUserGroupForCustomerIraqDto>> GetAllUserGroupForCustomerIraq()
    {
        List<ResultGetAllUserGroupForCustomerIraqDto> lstResultGetAllUserGroupForComboDto = _context.UserGroups.Select(x =>
            new ResultGetAllUserGroupForCustomerIraqDto()
            {
                CustomerGroupId = x.ID,
                Name = x.UserGroupTranslates.FirstOrDefault(u => u.LanguageId == languageId) != null ?
                    x.UserGroupTranslates.Single(u => u.LanguageId == languageId).Name : x.Name,
                ParentId = x.ParentId,
                IsNode = !_context.UserGroups.Any(xx => xx.ParentId == x.ID),
            }).ToList();

        string strMessage = "The list was returned correctly";

        return new ResultDto<List<ResultGetAllUserGroupForCustomerIraqDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstResultGetAllUserGroupForComboDto
        };
    }
}