using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModel.Queries.GetValueTypeForProductModelOff;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Store.ProductModelOff.Queries.GetValueTypeForProductModelOff;

public class GetValueTypeForProductModelOffService : IGetValueTypeForProductModelOffService
{
    private readonly IDataBaseContext _context;
    public GetValueTypeForProductModelOffService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultValueTypeForProductModelOffDto>> GetValueTypeForProductModelOff(string LangId)
    {
        Guid LanguageId = Guid.Parse(LangId);
        List<ResultValueTypeForProductModelOffDto> ValueType =
            _context.BaseInfos.Where(x => x.BaseInfoType.Name.ToLower() == "currencyorpercenttype")
                .Select(p => new ResultValueTypeForProductModelOffDto()
                {
                    Id = p.ID,
                    Name = p.Name,
                    ShowName = p.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        p.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : p.Name,
                    Order = p.Order
                }).OrderBy(x => x.Order).ToList();
        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultValueTypeForProductModelOffDto>>()
        {
            Data = ValueType,
            IsSuccess = true,
            Message = strMessage,
            ListCount = ValueType.Count
        };
    }
}
