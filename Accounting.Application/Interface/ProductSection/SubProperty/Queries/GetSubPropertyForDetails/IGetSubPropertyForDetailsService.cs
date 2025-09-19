using Accounting.Application.Services.ProductSection.SubProperty.Queries.GetSubPropertyForDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.SubProperty.Queries.GetSubPropertyForDetails;

public interface IGetSubPropertyForDetailsService
{
    ResultDto<ResultSubPropertyForDetailsDto> GetSubPropertyForDetails(RequestSubPropertyForDetailsDto Request);
}