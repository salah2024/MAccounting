using Accounting.Application.Interface.UserSection.Visitor.Commands.ActiveDeActiveVisitor;
using Accounting.Application.Interface.UserSection.Visitor.Commands.ChangeStatusLoginApp;
using Accounting.Application.Interface.UserSection.Visitor.Commands.DeleteMultipleVisitorByAdmin;
using Accounting.Application.Interface.UserSection.Visitor.Commands.DeleteVisitor;
using Accounting.Application.Interface.UserSection.Visitor.Commands.DeleteVisitorMedia;
using Accounting.Application.Interface.UserSection.Visitor.Commands.InsertVisitor;
using Accounting.Application.Interface.UserSection.Visitor.Commands.InsertVisitorGuilds;
using Accounting.Application.Interface.UserSection.Visitor.Commands.InsertVisitorInGroup;
using Accounting.Application.Interface.UserSection.Visitor.Commands.InsertVisitorMedia;
using Accounting.Application.Interface.UserSection.Visitor.Commands.UpdateVisitor;
using Accounting.Application.Interface.UserSection.Visitor.Queries.CheckForVisitor;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllGuildsForVisitor;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllLanguageForVisitorInsert;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllRegisterCustomer;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllUserGroupForVisitor;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllVisitor;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllVisitorForCombo;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllVisitorMedia;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetCountryForVisitorInsert;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetMediaTypeForVisitorMedia;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetRegisterByVisitor;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetSocialNumberTypeForUpdateVisitor;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetVisitorGroups;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetVisitorGuilds;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetVisitorMediaWithId;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetVisitorsInDictionary;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetVisitorWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Users;

public interface IVisitorFacad
{
    IGetAllVisitorForComboService GetAllVisitorForComboService { get; }
    IInsertVisitorService insertVisitorService { get; }
    IInsertVisitorInGroupService insertVisitorInGroupService { get; }
    IInsertVisitorGuildsService insertVisitorGuildsService { get; }
    IGetCountryForVisitorInsertService getCountryForVisitorInsertService { get; }
    IGetAllLanguageForVisitorInsertService getAllLanguageForVisitorInsertService { get; }
    IGetVisitorWithIdService getVisitorWithIdService { get; }
    IGetAllVisitorService getAllVisitorService { get; }
    IUpdateVisitorService updateVisitorService { get; }
    IDeleteVisitorService deleteVisitorService { get; }
    IGetVisitorGroupsService getVisitorGroupsService { get; }
    IGetVisitorGuildsService getVisitorGuildsService { get; }
    IGetAllGuildsForVisitorService getAllGuildsForVisitorService { get; }
    IGetAllUserGroupForVisitorService getAllUserGroupForVisitorService { get; }
    IActiveDeActiveVisitorService activeDeActiveVisitorService { get; }
    IGetAllVisitorMediaService getAllVisitorMediaService { get; }
    IDeleteVisitorMediaService deleteVisitorMediaService { get; }
    IInsertVisitorMediaService insertVisitorMediaService { get; }
    IGetMediaTypeForVisitorMediaService getMediaTypeForVisitorMediaService { get; }
    IGetVisitorMediaWithIdService getVisitorMediaWithIdService { get; }
    IGetSocialNumberTypeForUpdateVisitorService getSocialNumberTypeForUpdateVisitorService { get; }
    IGetRegisterByVisitorService registerByVisitorService { get; }
    IDeleteMultipleVisitorByAdminService deleteMultipleVisitorByAdminService { get; }

    IGetAllRegisterCustomerService getAllRegisterCustomerService { get; }
    IChangeStatusLoginAppService changeStatusLoginAppService { get; }
    IGetVisitorsInDictionaryService GetVisitorsInDictionaryService { get; }
    IGetVisitorFullName GetVisitorFullName { get; }
}