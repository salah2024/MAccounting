using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetAllGuildsForCustomer;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllGuildsForCustomer;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllGuildsForCustomerIraq;

public class GetAllGuildsForCustomerIraqService : IGetAllGuildsForCustomerIraqService
{
    private readonly IDataBaseContext _context;
    public GetAllGuildsForCustomerIraqService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultAllGuildsForCustomerIraqDto>> GetAllGuildsForCustomerIraq(ResultGetTokenDto reqFrm)
    {
        var languageId = Guid.Parse(reqFrm.LanguageId);
        int rowsCount = 0;
        var qryAllRole = _context.Guilds.Select(p => new ResultAllGuildsForCustomerIraqDto()
        {
            Id = p.ID,
            Name = p.GuildsTranslates.FirstOrDefault(g => g.LanguageId == languageId) != null ?
                p.GuildsTranslates.Single(g => g.LanguageId == languageId).Name : p.Name,
        }).AsQueryable();
        List<ResultAllGuildsForCustomerIraqDto> lstAllGuilds = new List<ResultAllGuildsForCustomerIraqDto>();
        string strMessage = "The list was returned correctly";
        lstAllGuilds = qryAllRole.ToList();
        return new ResultDto<List<ResultAllGuildsForCustomerIraqDto>>()
        {
            Data = lstAllGuilds,
            IsSuccess = true,
            Message = strMessage,
            ListCount = rowsCount
        };
    }
}