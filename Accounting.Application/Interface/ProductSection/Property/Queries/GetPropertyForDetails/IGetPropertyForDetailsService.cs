using Accounting.Application.Services.ProductSection.Property.Queries.GetPropertyForDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Property.Queries.GetPropertyForDetails;

public interface IGetPropertyForDetailsService
{
    ResultDto<ResultPropertyForDetailsDto> GetPropertyForDetails(RequestPropertyForDetailsDto Request);
}