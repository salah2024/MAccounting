using Accounting.Application.Services.ProductSection.Property.Queries.GetPropertyWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Property.Queries.GetPropertyWithId;

public interface IGetPropertyWithIdService
{
    ResultDto<ResultGetPropertyWithIdDto> GetPropertyWithId(RequestPropertyWithIdDto Request);
}