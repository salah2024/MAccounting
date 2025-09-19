using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Commands.DeleteBaseInfoType;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Commands.DeleteBaseInfoType;

public interface IDeleteBaseInfoTypeService
{
    ResultDto DeleteBaseInfoType(RequestDeleteBaseInfoTypeDto request);
}