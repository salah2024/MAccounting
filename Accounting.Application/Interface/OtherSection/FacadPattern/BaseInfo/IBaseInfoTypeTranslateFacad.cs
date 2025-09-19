using Accounting.Application.Interface.BaseInfoSection.BaseInfoTypeTranslate.Commands.DeleteBaseInfoTypeTranslate;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoTypeTranslate.Commands.InsertBaseInfoTypeTranslate;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoTypeTranslate.Commands.UpdateBaseInfoTypeTranslate;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoTypeTranslate.Queries.GetAllBaseInfoTypeTranslate;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoTypeTranslate.Queries.GetBaseInfoTypeTranslateWithId;
using Accounting.Application.Interface.ProductSection.BaseInfoTypeTranslate.Queries.GetAllLanguageForBaseInfoTypeTranslate;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfoType;

public interface IBaseInfoTypeTranslateFacad
{
    IGetAllBaseInfoTypeTranslateService getAllBaseInfoTypeTranslateService { get; }
    IInsertBaseInfoTypeTranslateService insertBaseInfoTypeTranslateService { get; }
    IGetBaseInfoTypeTranslateWithIdService getBaseInfoTypeTranslateWithIdService { get; }
    IUpdateBaseInfoTypeTranslateService updateBaseInfoTypeTranslateService { get; }
    IDeleteBaseInfoTypeTranslateService deleteBaseInfoTypeTranslateService { get; }
    IGetAllLanguageForBaseInfoTypeTranslateService getAllLanguageForBaseInfoTypeTranslateService { get; }
}