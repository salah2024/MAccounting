using Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetAllSellFactorForAutoDoc;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AutoDocumenting.Queries.GetAllSellFactorForAutoDoc;

public interface IGetAllSellFactorForAutoDocService
{
    ResultDto<List<ResultGetAllSellFactorForAutoDocDto>> GetAllSellFactorForAutoDoc(RequestGetAllSellFactorForAutoDocDto Request);
}
