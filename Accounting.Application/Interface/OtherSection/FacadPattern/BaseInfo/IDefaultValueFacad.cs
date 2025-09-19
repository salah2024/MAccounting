using Accounting.Application.Interface.BaseInfoSection.DefaultValue.Commands.DeleteDefaultValue;
using Accounting.Application.Interface.BaseInfoSection.DefaultValue.Commands.InsertNewDefaultValue;
using Accounting.Application.Interface.BaseInfoSection.DefaultValue.Commands.UpdateDefaultValue;
using Accounting.Application.Interface.BaseInfoSection.DefaultValue.Queries.GetAllDefaultValues;
using Accounting.Application.Interface.BaseInfoSection.DefaultValue.Queries.GetDefaultValueForDetails;
using Accounting.Application.Interface.BaseInfoSection.DefaultValue.Queries.GetDefaultValueWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;

public interface IDefaultValueFacad
{
    IInsertNewDefaultValueService insertNewDefaultValueService { get; }
    IUpdateDefaultValueService updateDefaultValueService { get; }
    IDeleteDefaultValueService deleteDefaultValueService { get; }
    IGetAllDefaultValuesService getAllDefaultValuesService { get; }
    IGetDefaultValueForDetailsService getDefaultValueForDetailsService { get; }
    IGetDefaultValueWithIdService getDefaultValueWithIdService { get; }
}