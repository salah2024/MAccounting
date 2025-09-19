using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Commands.DeleteBaseInfo;
using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Commands.InsertNewBaseInfo;
using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Commands.UpdateBaseInfo;
using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfo;
using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfoForCombo;
using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfoWithBaseInfoTypeName;
using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetAllClasses;
using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetAllUnitsInDictionary;
using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetBaseInfoForDetails;
using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetBaseInfoWithId;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetAllClasses;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;

public interface IBaseInfoFacad
{
    IInsertNewBaseInfoService insertNewBaseInfoService { get; }
    IUpdateBaseInfoService updateBaseInfoService { get; }
    IDeleteBaseInfoService deleteBaseInfoService { get; }
    IGetAllBaseInfoService getAllBaseInfoService { get; }
    IGetBaseInfoForDetailsService getBaseInfoForDetailsService { get; }
    IGetBaseInfoWithIdService getBaseInfoWithIdService { get; }
    IGetAllBaseInfoForComboService getAllBaseInfoForComboService { get; }
    IGetAllBaseInfoWithBaseInfoTypeNameService getAllBaseInfoWithBaseInfoTypeNameService { get; }
    IGetAllUnitsInDictionaryService GetAllUnitsInDictionaryService { get; }
    IGetAllClassesService GetAllClassesService { get; }
}