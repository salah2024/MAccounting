using Accounting.Common.Dto;
using Accounting.Application.Services.ProductSection.MenuTranslate.Queries.GetMenuTranslateWithId;

namespace Accounting.Application.Interface.BaseInfoSection.MenuTranslate.Queries.GetMenuTranslateWithId;

public interface IGetMenuTranslateWithIdService
{
    ResultDto<ResultGetMenuTranslateWithIdDto> GetMenuTranslateWithId(RequestGetMenuTranslateWithIdDto Request);
}