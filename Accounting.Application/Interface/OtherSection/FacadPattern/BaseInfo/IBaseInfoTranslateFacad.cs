using Accounting.Application.Interface.BaseInfoSection.BaseInfoTranslate.Commands.DeleteBaseInfoTranslate;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoTranslate.Commands.InsertBaseInfoTranslate;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoTranslate.Commands.UpdateBaseInfoTranslate;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoTranslate.Queries.GetAllBaseInfoTranslate;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoTranslate.Queries.GetBaseInfoTranslateWithId;
using Accounting.Application.Interface.ProductSection.BaseInfoTranslate.Queries.GetAllLanguageForBaseInfoTranslate;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;

public interface IBaseInfoTranslateFacad
{
    IGetAllBaseInfoTranslateService getAllBaseInfoTranslateService { get; }
    IInsertBaseInfoTranslateService insertBaseInfoTranslateService { get; }
    IGetBaseInfoTranslateWithIdService getBaseInfoTranslateWithIdService { get; }
    IUpdateBaseInfoTranslateService updateBaseInfoTranslateService { get; }
    IDeleteBaseInfoTranslateService deleteBaseInfoTranslateService { get; }
    IGetAllLanguageForBaseInfoTranslateService getAllLanguageForBaseInfoTranslateService { get; }
}