using Accounting.Application.Services.ProductSection.Property.Queries.GetAllPropertyWithSubProperties;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Property.Queries.GetAllPropertyWithSubProperties;

public interface IGetAllPropertyWithSubPropertiesService
{
    ResultDto<List<ResultGetAllPropertyWithSubPropertiesDto>> GetAllPropertyWithSubProperties(RequestGetAllPropertyWithSubPropertiesDto Request);
}