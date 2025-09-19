using Accounting.Application.Services.ProductSection.Property.Commands.InsertNewProperty;
using Accounting.Application.Services.ProductSection.Property.Forms.InsertNewProperty;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Property.Commands.InsertNewProperty;

public interface IInsertNewPropertyService
{
    ResultDto<ResultInsertNewPropertyDto> InsertNewProperty(NewPropertyFrm reqFrm);
}