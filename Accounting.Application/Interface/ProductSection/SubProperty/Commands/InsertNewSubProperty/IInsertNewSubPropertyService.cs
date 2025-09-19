using Accounting.Application.Services.ProductSection.SubProperty.Commands.InsertNewSubProperty;
using Accounting.Application.Services.ProductSection.SubProperty.Forms.InsertNewSubProperty;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.SubProperty.Commands.InsertNewSubProperty;

public interface IInsertNewSubPropertyService
{
    ResultDto<ResultInsertNewSubPropertyDto> InsertNewSubProperty(NewSubPropertyFrm reqFrm);
}