using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetAllLanguageForCustomerInsert;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllLanguageForCustomerInsert;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.IraqSection.UserSection.Customer.GetAllLanguageForCustomerInsertIraq;

public class GetAllLanguageForCustomerInsertIraqService : IGetAllLanguageForCustomerInsertIraqService
{
    private readonly IDataBaseContext _context;
    public GetAllLanguageForCustomerInsertIraqService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllLanguageForCustomerIraqDto>> GetAllLanguageForCustomerInsertIraq()
    {
        List<ResultGetAllLanguageForCustomerIraqDto> lstResultGetAllLanguageForComboDto =
            _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(x => x.BaseInfoType.Name.ToLower() == "language").Select(p => new ResultGetAllLanguageForCustomerIraqDto
                {
                    LanguageName = p.Name,
                    LanguageId = p.ID,
                }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllLanguageForCustomerIraqDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstResultGetAllLanguageForComboDto,
        };
    }
}