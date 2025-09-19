using Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Commands.DeleteBaseInfoType;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Commands.InsertDataToBaseInfo;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Commands.InsertNewBaseInfoType;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Commands.UpdateBaseInfoType;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Queries.GetAllBaseInfoType;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Queries.GetAllBaseInfoTypeForCombo;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Queries.GetBaseInfoTypeForDetails;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Queries.GetBaseInfoTypeWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;

public interface IBaseInfoTypeFacad
{
    IInsertNewBaseInfoTypeService insertNewBaseInfoTypeService { get; }
    IUpdateBaseInfoTypeService updateBaseInfoTypeService { get; }
    IDeleteBaseInfoTypeService deleteBaseInfoTypeService { get; }
    IGetAllBaseInfoTypeService getAllBaseInfoTypeService { get; }
    IGetBaseInfoTypeForDetailsService getBaseInfoTypeForDetailsService { get; }
    IGetBaseInfoTypeWithIdService getBaseInfoTypeWithIdService { get; }
    IGetAllBaseInfoTypeForComboService getAllBaseInfoTypeForComboService { get; }
    IInsertDataToBaseInfoTypeService insertDataToBaseInfoTypeService { get; }
}