using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Commands.UpdateAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Forms;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.AccountingHeadCostCenter;
using Accounting.Domain.Entities.AccountingHeadCostCenter.AccountingHeadCostCenterSelectedCostCenterGroup;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Commands.UpdateAccountingHead;

public class UpdateAccountingHeadService : IUpdateAccountingHeadService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    #region constructor

    public UpdateAccountingHeadService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    #endregion

    #region  UpdateAccountingHead
    public ResultDto<List<ResultAccountingHeadInDocumentDto>> UpdateAccountingHead(UpdateAccountingHeadFrm reqFrm)
    {
        clsAccountingHead currentAccountingHead = _context.AccountingHeads.FirstOrDefault(a => a.ID == reqFrm.AccountingHeadId);
        bool IsAccessForEdit = false;
        if (currentAccountingHead != null)
        {
            if (currentAccountingHead.ParentId != null)
            {
                if (IsAccessForEdit)
                {
                    if (reqFrm.IsHasChild == false && countChild(currentAccountingHead) > 0)
                    {
                        return new ResultDto<List<ResultAccountingHeadInDocumentDto>>()
                        {
                            IsSuccess = false,
                            Message = "can not Update,this record has child and can not change IsHasChild to false value",
                            Data = new List<ResultAccountingHeadInDocumentDto>()
                        };

                    }
                    else
                    {
                        editCurrentAccountingHead(currentAccountingHead, reqFrm);
                        if (currentAccountingHead.IsHasActionToChild)
                        {
                            editChildCurrentAccountingHead(currentAccountingHead, reqFrm);
                        }
                        return new ResultDto<List<ResultAccountingHeadInDocumentDto>>()
                        {
                            IsSuccess = true,
                            Message = "Update was successful",
                            Data = new List<ResultAccountingHeadInDocumentDto>()
                        };
                    }
                }
                else
                {
                    if (reqFrm.IsHasChild == false && countChild(currentAccountingHead) > 0)
                    {
                        return new ResultDto<List<ResultAccountingHeadInDocumentDto>>()
                        {
                            IsSuccess = false,
                            Message = "can not Update,this record has child and can not change IsHasChild to false value",
                            Data = new List<ResultAccountingHeadInDocumentDto>()
                        };
                    }
                    else
                    {
                        //ایجاد یک نمونه از کلاس برای دریافت آخرین سطح سرفصل حساب
                        List<AccountingHeadNodeDto> lstAccountingHeadNode = new List<AccountingHeadNodeDto>();
                        //دریافت آخرین سطح سرفصل حساب
                        List<AccountingHeadNodeDto> resultLstAccountingHeadNode = searchAllNodes(currentAccountingHead, lstAccountingHeadNode);
                        //ایجاد یک نمونه از کلاس برای دریافت اسنادی که با سرفصل حساب جاری ثبت شده اند
                        List<ResultAccountingHeadInDocumentDto> lstAccountingHeadInDocument = new List<ResultAccountingHeadInDocumentDto>();
                        //دریافت سرفصل هایی که از آنها در داکیومت استفاده شده است
                        List<ResultAccountingHeadInDocumentDto> resultLstAccountingHeadInDocument = checkNodeInDocument(resultLstAccountingHeadNode, lstAccountingHeadInDocument);
                        //بررسی اینکه آیا برای سرفصل حساب جاری سندی ثبت شده است یا خیر
                        if (resultLstAccountingHeadInDocument.Count > 0)
                        {
                            return new ResultDto<List<ResultAccountingHeadInDocumentDto>>()
                            {
                                IsSuccess = false,
                                Message = "can not Update,this record has use in document",
                                Data = resultLstAccountingHeadInDocument
                            };
                        }
                        else
                        {
                            editCurrentAccountingHead(currentAccountingHead, reqFrm);

                            if (currentAccountingHead.IsHasActionToChild)
                            {
                                editChildCurrentAccountingHead(currentAccountingHead, reqFrm);
                            }
                            return new ResultDto<List<ResultAccountingHeadInDocumentDto>>()
                            {
                                IsSuccess = true,
                                Message = "Update was successful",
                                Data = new List<ResultAccountingHeadInDocumentDto>()
                            };
                        }
                    }
                }
            }
            else
            {
                return new ResultDto<List<ResultAccountingHeadInDocumentDto>>()
                {
                    IsSuccess = false,
                    Message = "this record is accounting group con not update",
                    Data = new List<ResultAccountingHeadInDocumentDto>()

                };
            }
        }
        else
        {
            return new ResultDto<List<ResultAccountingHeadInDocumentDto>>()
            {
                IsSuccess = false,
                Message = "The record was not found",
                Data = new List<ResultAccountingHeadInDocumentDto>()

            };
        }
    }
    #endregion

    #region checkNodeInDocument

    private List<ResultAccountingHeadInDocumentDto> checkNodeInDocument(List<AccountingHeadNodeDto> resultLstAccountingHeadNode, List<ResultAccountingHeadInDocumentDto> lstAccountingHeadInDocument)
    {
        bool isExist = false;
        foreach (var item in resultLstAccountingHeadNode)
        {
            isExist = _context.DocumentDetailses.Any(d => d.AccountingHeadId == item.Id);
            if (isExist)
            {
                ResultAccountingHeadInDocumentDto resultAccountingHeadInDocument =
                    new ResultAccountingHeadInDocumentDto()
                    {
                        AccountingHeadId = item.Id,
                        AccountingHeadName = item.Name
                    };
                lstAccountingHeadInDocument.Add(resultAccountingHeadInDocument);
            }
        }

        return lstAccountingHeadInDocument;
    }

    #endregion

    #region searchAllNodes

    private List<AccountingHeadNodeDto> searchAllNodes(clsAccountingHead accountingHead, List<AccountingHeadNodeDto> lstAccountingHeadNode)
    {
        List<clsAccountingHead> lstAccountingHeads = _context.AccountingHeads.Where(a => a.ParentId == accountingHead.ID).ToList();
        if (lstAccountingHeads.Count == 0)
        {
            AccountingHeadNodeDto accountingHeadNode = new AccountingHeadNodeDto()
            {
                Id = accountingHead.ID,
                Name = accountingHead.Name
            };
            lstAccountingHeadNode.Add(accountingHeadNode);
        }
        else
        {
            foreach (var item in lstAccountingHeads)
            {

                searchAllNodes(item, lstAccountingHeadNode);

            }
        }

        return lstAccountingHeadNode;
    }

    #endregion

    #region editCurrentAccountingHead

    private void editCurrentAccountingHead(clsAccountingHead accountingHead, UpdateAccountingHeadFrm reqFrm)
    {
        //List<clsAccountingHead> lstAccountingHeads = _context.AccountingHeads.Where(a => a.ParentId == accountingHead.ID).ToList();
        Guid AccountingHeadId = accountingHead.ID;
        accountingHead.Name = reqFrm.Name;
        accountingHead.Description = reqFrm.description;
        accountingHead.DisplayName = reqFrm.DisplayName;
        accountingHead.Color = reqFrm.Color;
        accountingHead.QuickCode = reqFrm.QuickCode;
        accountingHead.IsPerson = reqFrm.IsPerson;
        accountingHead.IsHasChild = reqFrm.IsHasChild;
        accountingHead.IsHasActionToChild = reqFrm.IsHasActionToChild;
        accountingHead.UseBuyAndSell = reqFrm.UseBuyAndSell;
        accountingHead.IsCommercial = reqFrm.IsCommercial;

        List<clsAccountingHeadUserGroup> currentAccountingHeadUserGroups = _context.AccountingHeadUserGroups.Where(x => x.AccountingHeadId == AccountingHeadId).ToList();
        foreach (var item in currentAccountingHeadUserGroups)
        {
            item.IsDeleted = true;
            item.RemoveDateTime = DateTime.Now;
        }
        foreach (var item in reqFrm.lstUserGroups)
        {
            clsAccountingHeadUserGroup accountingHeadUserGroup = new clsAccountingHeadUserGroup()
            {
                AccountingHeadId = AccountingHeadId,
                UserGroupId = item.UserGroupId,
            };
            _context.AccountingHeadUserGroups.Add(accountingHeadUserGroup);
        }
        List<clsAccountingHeadCostCenter> currentAccountingHeadCostCenters = _context.AccountingHeadCostCenters.Where(x => x.AccountingHeadId == AccountingHeadId).ToList();
        foreach (var item in currentAccountingHeadCostCenters)
        {
            item.IsDeleted = true;
            item.RemoveDateTime = DateTime.Now;
            List<clsAccountingHeadCostCenterSelectedCostCenterGroup> currentAccountingHeadCostCenterSelectedCostCenterGroups =
                _context.AccountingHeadCostCenterSelectedCostCenterGroups.Where(x => x.AccountingHeadCostCenterId == item.ID).ToList();
            foreach (var item1 in currentAccountingHeadCostCenterSelectedCostCenterGroups)
            {
                item1.IsDeleted = true;
                item1.RemoveDateTime = DateTime.Now;
            }
        }
        foreach (var item in reqFrm.lstCostCenters)
        {
            Guid gAccountingHeadCostCenterId = Guid.NewGuid();
            clsAccountingHeadCostCenter accountingHeadCostCenter = new clsAccountingHeadCostCenter()
            {
                ID = gAccountingHeadCostCenterId,
                AccountingHeadId = AccountingHeadId,
                CostCenterId = item.CostCenterId,
            };
            _context.AccountingHeadCostCenters.Add(accountingHeadCostCenter);
            foreach (var item1 in item.lstCostCenterGroup)
            {
                clsAccountingHeadCostCenterSelectedCostCenterGroup accountingHeadCostCenterSelectedCostCenterGroup
                    = new clsAccountingHeadCostCenterSelectedCostCenterGroup()
                    {
                        AccountingHeadCostCenterId = gAccountingHeadCostCenterId,
                        CostCenterId = item.CostCenterId
                    };
                _context.AccountingHeadCostCenterSelectedCostCenterGroups.Add(accountingHeadCostCenterSelectedCostCenterGroup);
            }
        }
        _context.SaveChanges();
    }

    #endregion

    #region editChildCurrentAccountingHead
    private void editChildCurrentAccountingHead(clsAccountingHead accountingHead, UpdateAccountingHeadFrm reqFrm)
    {
        List<clsAccountingHead> lstChildAccountingHeads = _context.AccountingHeads.Where(a => a.ParentId == accountingHead.ID).ToList();
        foreach (var item in lstChildAccountingHeads)
        {
            accountingHead.QuickCode = item.QuickCode;
            accountingHead.IsPerson = reqFrm.IsPerson;
            accountingHead.IsHasChild = reqFrm.IsHasChild;
            accountingHead.IsHasActionToChild = reqFrm.IsHasActionToChild;
            accountingHead.UseBuyAndSell = reqFrm.UseBuyAndSell;
            accountingHead.IsCommercial = reqFrm.IsCommercial;
            accountingHead.UpdateDateTime = DateTime.Now;
            List<clsAccountingHeadUserGroup> currentAccountingHeadUserGroups = _context.AccountingHeadUserGroups.Where(x => x.AccountingHeadId == accountingHead.ID).ToList();
            foreach (var item1 in currentAccountingHeadUserGroups)
            {
                item1.IsDeleted = true;
                item1.RemoveDateTime = DateTime.Now;
            }
            foreach (var item2 in reqFrm.lstUserGroups)
            {
                clsAccountingHeadUserGroup accountingHeadUserGroup = new clsAccountingHeadUserGroup()
                {
                    AccountingHeadId = accountingHead.ID,
                    UserGroupId = item2.UserGroupId,
                };
                _context.AccountingHeadUserGroups.Add(accountingHeadUserGroup);
            }
            List<clsAccountingHeadCostCenter> currentAccountingHeadCostCenters = _context.AccountingHeadCostCenters.Where(x => x.AccountingHeadId == accountingHead.ID).ToList();
            foreach (var item3 in currentAccountingHeadCostCenters)
            {
                item3.IsDeleted = true;
                item3.RemoveDateTime = DateTime.Now;
                List<clsAccountingHeadCostCenterSelectedCostCenterGroup> currentAccountingHeadCostCenterSelectedCostCenterGroups =
                    _context.AccountingHeadCostCenterSelectedCostCenterGroups.Where(x => x.AccountingHeadCostCenterId == item3.ID).ToList();
                foreach (var item4 in currentAccountingHeadCostCenterSelectedCostCenterGroups)
                {
                    item4.IsDeleted = true;
                    item4.RemoveDateTime = DateTime.Now;
                }
            }
            foreach (var item5 in reqFrm.lstCostCenters)
            {
                Guid gAccountingHeadCostCenterId = Guid.NewGuid();
                clsAccountingHeadCostCenter accountingHeadCostCenter = new clsAccountingHeadCostCenter()
                {
                    ID = gAccountingHeadCostCenterId,
                    AccountingHeadId = accountingHead.ID,
                    CostCenterId = item5.CostCenterId,
                };
                _context.AccountingHeadCostCenters.Add(accountingHeadCostCenter);
                foreach (var item6 in item5.lstCostCenterGroup)
                {
                    clsAccountingHeadCostCenterSelectedCostCenterGroup accountingHeadCostCenterSelectedCostCenterGroup
                        = new clsAccountingHeadCostCenterSelectedCostCenterGroup()
                        {
                            AccountingHeadCostCenterId = gAccountingHeadCostCenterId,
                            CostCenterId = item5.CostCenterId
                        };
                    _context.AccountingHeadCostCenterSelectedCostCenterGroups.Add(accountingHeadCostCenterSelectedCostCenterGroup);
                }
            }
            _context.SaveChanges();
            editChildCurrentAccountingHead(item, reqFrm);

        }
    }

    #endregion

    #region countChild

    private int countChild(clsAccountingHead accountingHead)
    {
        return _context.AccountingHeads.Count(a => a.ParentId == accountingHead.ID);
    }

    #endregion





}