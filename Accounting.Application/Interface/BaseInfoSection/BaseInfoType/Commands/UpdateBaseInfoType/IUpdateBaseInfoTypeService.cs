using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Forms.UpdateBaseInfoType;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Commands.UpdateBaseInfoType;

public interface IUpdateBaseInfoTypeService
{
    ResultDto UpdateBaseInfoType(UpdateBaseInfoTypeFrm reqFrm);
}