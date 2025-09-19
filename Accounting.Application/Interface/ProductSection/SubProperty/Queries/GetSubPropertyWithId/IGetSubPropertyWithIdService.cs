using Accounting.Application.Services.ProductSection.SubProperty.Queries.GetSubPropertyWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.SubProperty.Queries.GetSubPropertyWithId;

public interface IGetSubPropertyWithIdService
{
    ResultDto<ResultGetSubPropertyWithIdDto> GetSubPropertyWithId(RequestSubPropertyWithIdDto Request);
}