using Accounting.Application.Services.ProductSection.PropertySubProperty.Queries.GetAllPropertySubProperty;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.PropertySubProperty.Queries.GetAllPropertySubProperty;

public interface IGetAllPropertySubPropertyService
{
    ResultDto<List<ResultGetAllPropertySubPropertyDto>> GetAllPropertySubProperty();
}