using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Commands.InsertNewAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.AccountingHeadCostCenter;
using Accounting.Domain.Entities.AccountingHeadCostCenter.AccountingHeadCostCenterSelectedCostCenterGroup;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Accounting.Common.Constants;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Domain.Entities.BaseInfo;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Commands.InsertNewAccountingHead;

public class InsertNewAccountingHeadService(IDataBaseContext context, IDateTimeService dateTimeService) : IInsertNewAccountingHeadService
{
    #region Property
    private readonly IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    #endregion

    #region InsertNewAccountingHead
    public ResultDto<ResultAddNewAccountingHeadDto> InsertNewAccountingHead(NewAccountingHeadFrm request)
    {
        clsAccountingHead ParentAccountingHead = _context.AccountingHeads.Include(x => x.AccountingHeadCostCenter).Where(x => x.ID == request.ParentId).FirstOrDefault();

        if (request.IsDetailed)
        {
            if (request.lstRequiredDetailed==null)
            {
                return new ResultDto<ResultAddNewAccountingHeadDto>()
                {
                    IsSuccess = false,
                    Message = "RequiredDetailed have not be empty",
                    Data = new ResultAddNewAccountingHeadDto()
                };
            }
        }
        if (ParentAccountingHead != null)
        {
            if (ParentAccountingHead.ParentId != null)
            {
                if (ParentAccountingHead.IsHasChild)
                {
                    clsAccountingHead AccountingHead = InsertAccountingHeadParentNotAccountingGroup(request, ParentAccountingHead); // insert bar asas inke parent accounting group bashad
                    return new ResultDto<ResultAddNewAccountingHeadDto>()
                    {
                        IsSuccess = true,
                        Message = ConstantKeys.InsertDoneSuccessfully, //"insert was done correctly",//درج بدرستی صورت گرفت
                        Data = new ResultAddNewAccountingHeadDto()
                        {
                            AccountingHeadId = AccountingHead.ID,
                        }
                    };
                }
                else
                {
                    return new ResultDto<ResultAddNewAccountingHeadDto>()
                    {
                        IsSuccess = false,
                        Message = "cloud not insert in sub this parent,IsHasChild is false",
                        Data = new ResultAddNewAccountingHeadDto()
                    };
                }
            }
            else
            {
                clsAccountingHead AccountingHead = InsertAccountingHeadParentAccountingGroup(request, ParentAccountingHead);
                return new ResultDto<ResultAddNewAccountingHeadDto>()
                {
                    IsSuccess = true,
                    Message = ConstantKeys.InsertDoneSuccessfully, //"insert was done correctly",//درج بدرستی صورت گرفت
                    Data = new ResultAddNewAccountingHeadDto()
                    {
                        AccountingHeadId = AccountingHead.ID,
                    }
                };
            }
        }
        else
        {
            return new ResultDto<ResultAddNewAccountingHeadDto>()
            {
                IsSuccess = false,
                Message = "the parent was not found",
                Data = new ResultAddNewAccountingHeadDto()
            };
        }
    }
    #endregion
    #region InsertAccountingHeadParentNotAccountingGroup
    private clsAccountingHead InsertAccountingHeadParentNotAccountingGroup(NewAccountingHeadFrm request, clsAccountingHead ParentAccountingHead)
    {
        Guid AccountingHeadId = Guid.NewGuid();
        clsAccountingHead AccountingHead = new clsAccountingHead()
        {
            ID = AccountingHeadId,
            ParentId = request.ParentId,
            Name = request.Name,
            Code = request.Code,
            Color = request.Color,
            Description = request.Description,
            DisplayName = request.DisplayName,
            Nature = request.Nature,
            QuickCode = request.QuickCode,
            IsPerson = ParentAccountingHead.IsHasActionToChild == true ? ParentAccountingHead.IsPerson : request.IsPerson,
            IsCheque = request.IsCheque,
            IsPos = request.IsPos,
            IsCart = request.IsCart,
            IsHasChild = request.IsHasChild,
            IsHasActionToChild = request.IsHasActionToChild,
            UseBuyAndSell = request.UseBuyAndSell,
            IsCommercial = request.IsCommercial,
            InsertDateTime = _now
        };
        _context.AccountingHeads.Add(AccountingHead);
        if (ParentAccountingHead.IsHasActionToChild)
        {
            if (ParentAccountingHead.IsPerson)
            {
                foreach (var item in request.lstUserGroups)
                {
                    clsAccountingHeadUserGroup accountingHeadUserGroup = new clsAccountingHeadUserGroup()
                    {
                        AccountingHeadId = AccountingHeadId,
                        UserGroupId = item.UserGroupId,
                    };
                    _context.AccountingHeadUserGroups.Add(accountingHeadUserGroup);
                }
            }

            var lstAccountingHeadCostCenterParent = ParentAccountingHead.AccountingHeadCostCenter.ToList();
            foreach (var item in lstAccountingHeadCostCenterParent)
            {
                Guid gAccountingHeadCostCenterId = Guid.NewGuid();
                clsAccountingHeadCostCenter accountingHeadCostCenter = new clsAccountingHeadCostCenter()
                {
                    ID = gAccountingHeadCostCenterId,
                    AccountingHeadId = AccountingHeadId,
                    CostCenterId = item.CostCenterId,
                };
                _context.AccountingHeadCostCenters.Add(accountingHeadCostCenter);
                foreach (var item1 in request.lstCostCenters)
                {
                    if (item1.CostCenterId == item.CostCenterId)
                    {
                        foreach (var item2 in item1.lstCostCenterGroup)
                        {
                            clsAccountingHeadCostCenterSelectedCostCenterGroup accountingHeadCostCenterSelectedCostCenterGroup
                                = new clsAccountingHeadCostCenterSelectedCostCenterGroup()
                                {
                                    AccountingHeadCostCenterId = gAccountingHeadCostCenterId,
                                    CostCenterId = item2.CostCenterGroupId,
                                };
                            _context.AccountingHeadCostCenterSelectedCostCenterGroups.Add(accountingHeadCostCenterSelectedCostCenterGroup);
                        }
                    }
                }
            }
        }
        else
        {
            foreach (var item in request.lstUserGroups)
            {
                clsAccountingHeadUserGroup accountingHeadUserGroup = new clsAccountingHeadUserGroup()
                {
                    AccountingHeadId = AccountingHeadId,
                    UserGroupId = item.UserGroupId,
                };
                _context.AccountingHeadUserGroups.Add(accountingHeadUserGroup);
            }

            foreach (var item in request.lstCostCenters)
            {
                Guid gAccountingHeadCostCenterId = Guid.NewGuid();
                clsAccountingHeadCostCenter accountingHeadCostCenter = new clsAccountingHeadCostCenter()
                {
                    ID = gAccountingHeadCostCenterId,
                    AccountingHeadId = AccountingHeadId,
                    CostCenterId = item.CostCenterId,
                };
                _context.AccountingHeadCostCenters.Add(accountingHeadCostCenter);
                if (item.lstCostCenterGroup != null)
                {
                    foreach (var item1 in item.lstCostCenterGroup)
                    {
                        clsAccountingHeadCostCenterSelectedCostCenterGroup accountingHeadCostCenterSelectedCostCenterGroup
                            = new clsAccountingHeadCostCenterSelectedCostCenterGroup()
                            {
                                AccountingHeadCostCenterId = gAccountingHeadCostCenterId,
                                CostCenterId = item1.CostCenterGroupId
                            };
                        _context.AccountingHeadCostCenterSelectedCostCenterGroups.Add(accountingHeadCostCenterSelectedCostCenterGroup);
                    }
                }
            }

        }
        _context.SaveChanges();
        return AccountingHead;
    }
    #endregion
    #region InsertAccountingHeadParentAccountingGroup
    private clsAccountingHead InsertAccountingHeadParentAccountingGroup(NewAccountingHeadFrm request, clsAccountingHead ParentAccountingHead)
    {
        Guid AccountingHeadId = Guid.NewGuid();
        clsAccountingHead AccountingHead = new clsAccountingHead()
        {
            ID = AccountingHeadId,
            ParentId = request.ParentId,
            Name = request.Name,
            Code = request.Code,
            Color = request.Color,
            Description = request.Description,
            DisplayName = request.DisplayName,
            Nature = request.Nature,
            QuickCode = request.QuickCode,
            IsPerson = request.IsPerson,
            IsCheque = request.IsCheque,
            IsPos = request.IsPos,
            IsCart = request.IsCart,
            IsHasChild = request.IsHasChild,
            IsHasActionToChild = request.IsHasActionToChild,
            IsDetailed = request.IsDetailed,
            UseBuyAndSell = request.UseBuyAndSell,
            IsCommercial = request.IsCommercial,
            InsertDateTime = _now
        };
        _context.AccountingHeads.Add(AccountingHead);

        clsAccountingHeadRequiredDetailed accountingHeadRequiredDetailed = new clsAccountingHeadRequiredDetailed
        {
            AccountingHeadId = AccountingHeadId,
            InsertDateTime = _now,
        };


        List<Guid> lstRequiredDetaileds = request.lstRequiredDetailed;

        List<clsBaseInfo> lstBIs = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "AccountingHeadRequiredDetailed".ToLower()).ToList();
        foreach (var BI in lstBIs)
        {
            foreach (var Required in lstRequiredDetaileds)
            {
                if (BI.ID == Required)
                {
                    switch (BI.Name.ToLower())
                    {
                        case "size":
                            {
                                accountingHeadRequiredDetailed.IsSize = true;
                                break;
                            }
                        case "color":
                            {
                                accountingHeadRequiredDetailed.IsColor = true;
                                break;
                            }
                        case "weight":
                            {
                                accountingHeadRequiredDetailed.IsWeight = true;
                                break;
                            }
                        case "storehouse":
                            {
                                accountingHeadRequiredDetailed.IsStorehouse = true;
                                break;
                            }
                        case "properties":
                            {
                                accountingHeadRequiredDetailed.IsProperties = true;
                                break;
                            }
                        case "productmodelstock":
                            {
                                accountingHeadRequiredDetailed.IsProductModelStock = true;
                                break;
                            }
                        case "productmodelstockcount":
                            {
                                accountingHeadRequiredDetailed.IsProductModelStockCount = true;
                                break;
                            }
                        case "accountnumber":
                            {
                                accountingHeadRequiredDetailed.IsAccountNumber = true;
                                break;
                            }
                        default:
                            break;
                    }
                }
            }
        }
        //clsAccountingHeadRequiredDetailed accountingHeadRequiredDetailed = new clsAccountingHeadRequiredDetailed
        //{
        //    AccountingHeadId = AccountingHeadId,
        //    InsertDateTime = _now,
        //    IsAccountNumber = request.RequiredDetailed.IsAccountNumber,
        //    IsColor = request.RequiredDetailed.IsColor,
        //    IsProductModelStock = request.RequiredDetailed.IsProductModelStock,
        //    IsProperties = request.RequiredDetailed.IsProperties,
        //    IsSize = request.RequiredDetailed.IsSize,
        //    IsStorehouse = request.RequiredDetailed.IsStorehouse,
        //    IsProductModelStockCount = request.RequiredDetailed.IsProductModelStockCount,
        //    IsWeight = request.RequiredDetailed.IsWeight,
        //};
        _context.AccountingHeadRequiredDetaileds.Add(accountingHeadRequiredDetailed);

        foreach (var item in request.lstUserGroups)
        {
            clsAccountingHeadUserGroup accountingHeadUserGroup = new clsAccountingHeadUserGroup()
            {
                AccountingHeadId = AccountingHeadId,
                UserGroupId = item.UserGroupId,
            };
            _context.AccountingHeadUserGroups.Add(accountingHeadUserGroup);
        }

        foreach (var item in request.lstCostCenters)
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
                        CostCenterId = item1.CostCenterGroupId
                    };
                _context.AccountingHeadCostCenterSelectedCostCenterGroups.Add(accountingHeadCostCenterSelectedCostCenterGroup);
            }
        }
        _context.SaveChanges();
        return AccountingHead;
    }
    #endregion
}