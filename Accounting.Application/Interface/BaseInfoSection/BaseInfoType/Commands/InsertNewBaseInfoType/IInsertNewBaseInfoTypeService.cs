using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Commands.InsertNewBaseInfoType;
using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Forms.InsertNewBaseInfoType;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Commands.InsertNewBaseInfoType;

public interface IInsertNewBaseInfoTypeService
{
    ResultDto<ResultInsertNewBaseInfoTypeDto> InsertNewBaseInfoType(NewBaseInfoTypeFrm reqFrm);
}